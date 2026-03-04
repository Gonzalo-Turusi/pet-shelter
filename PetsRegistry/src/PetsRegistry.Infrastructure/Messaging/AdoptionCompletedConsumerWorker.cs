using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PetShelter.Contracts.Events;
using PetShelter.Contracts.Messaging;
using PetsRegistry.Application;
using PetsRegistry.Domain.Entities;
using PetsRegistry.Domain.Status;
using PetsRegistry.Domain.ValueObjects;
using PetsRegistry.Infrastructure.Outbox;
using PetsRegistry.Infrastructure.Persistence;
using Polly;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PetsRegistry.Infrastructure.Messaging;

public class AdoptionCompletedConsumerWorker : BackgroundService
{
    private readonly RabbitMqSettings _settings;
    private readonly IAnimalRepository _animalRepository;
    private readonly MongoOutboxStore _outboxStore;
    private readonly IMongoCollection<ProcessedAdoptionEventDocument> _processedCollection;
    private readonly IAdoptionFailureSimulator? _failureSimulator;
    private readonly ILogger<AdoptionCompletedConsumerWorker> _logger;
    private const string QueueName = "petsregistry.adoption.completed";
    private const int MaxRetryCount = 3;

    public AdoptionCompletedConsumerWorker(
        IOptions<RabbitMqSettings> options,
        IAnimalRepository animalRepository,
        MongoOutboxStore outboxStore,
        IMongoClient mongoClient,
        IOptions<MongoDbSettings> mongoSettings,
        ILogger<AdoptionCompletedConsumerWorker> logger,
        IAdoptionFailureSimulator? failureSimulator = null)
    {
        _settings = options.Value;
        _animalRepository = animalRepository;
        _outboxStore = outboxStore;
        _failureSimulator = failureSimulator;
        _logger = logger;
        var db = mongoClient.GetDatabase(mongoSettings.Value.DatabaseName);
        _processedCollection = db.GetCollection<ProcessedAdoptionEventDocument>("processed_adoption_events");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.UserName,
            Password = _settings.Password
        };

        await Task.Yield();
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();
        channel.ExchangeDeclare(AdoptionEventsConstants.ExchangeName, ExchangeType.Topic, durable: true);
        channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
        channel.QueueBind(QueueName, AdoptionEventsConstants.ExchangeName, AdoptionEventsConstants.AdoptionCompletedRoutingKey);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += async (_, ea) =>
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var evt = JsonSerializer.Deserialize<AdoptionCompletedEvent>(json);
            if (evt == null)
            {
                channel.BasicAck(ea.DeliveryTag, false);
                return;
            }

            try
            {
                if (_failureSimulator?.ShouldFailAndDecrement() == true)
                    throw new InvalidOperationException("Simulated failure for testing retries/rollback");

                var alreadyProcessed = await _processedCollection.Find(x => x.EventId == evt.EventId).AnyAsync(stoppingToken);
                if (alreadyProcessed)
                {
                    _logger.LogDebug("Adoption event {EventId} already processed, skipping", evt.EventId);
                    channel.BasicAck(ea.DeliveryTag, false);
                    return;
                }

                var retryPolicy = Policy
                    .Handle<Exception>()
                    .WaitAndRetryAsync(MaxRetryCount,
                        retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                        (ex, _) => _logger.LogWarning(ex, "Retrying AdoptionCompleted processing"));

                await retryPolicy.ExecuteAsync(async () =>
                {
                    var animal = await _animalRepository.GetByIdAsync(evt.AnimalId, stoppingToken);
                    if (animal == null)
                        throw new InvalidOperationException($"Animal {evt.AnimalId} not found");
                    var newStatus = new AdoptedStatus(evt.CompletedAt, PersonId.From(evt.PersonId));
                    animal.ChangeStatus(newStatus);
                    await _animalRepository.UpdateAsync(animal, stoppingToken);
                    await _processedCollection.InsertOneAsync(
                        new ProcessedAdoptionEventDocument { EventId = evt.EventId, ProcessedAt = DateTime.UtcNow },
                        cancellationToken: stoppingToken);
                });
                channel.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AdoptionCompleted failed after {Count} retries", MaxRetryCount);
                try
                {
                    var failedEvt = new AdoptionCompletedFailedEvent(
                        EventId: Guid.NewGuid(),
                        AnimalId: evt.AnimalId,
                        AdoptionId: evt.AdoptionId,
                        Reason: ex.Message,
                        FailedAt: DateTime.UtcNow);
                    var payload = JsonSerializer.Serialize(failedEvt);
                    await _outboxStore.AddEntryStandaloneAsync(new OutboxEntry("AdoptionCompletedFailed", payload), stoppingToken);
                }
                catch (Exception outboxEx)
                {
                    _logger.LogError(outboxEx, "Failed to write AdoptionCompletedFailed to outbox");
                }
                channel.BasicAck(ea.DeliveryTag, false);
            }
        };
        channel.BasicConsume(QueueName, autoAck: false, consumer: consumer);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
