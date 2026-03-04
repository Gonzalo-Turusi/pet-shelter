using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PetShelter.Contracts.Events;
using PetShelter.Contracts.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using ShelterAdoption.Application;
using ShelterAdoption.Domain;

namespace ShelterAdoption.Infrastructure.Messaging;

public class AnimalEventsConsumerWorker : BackgroundService
{
    private readonly RabbitMqSettings _settings;
    private readonly IAdoptableAnimalViewRepository _viewRepository;
    private readonly ILogger<AnimalEventsConsumerWorker> _logger;
    private const string QueueName = "shelteradoption.animal-events";

    public AnimalEventsConsumerWorker(
        IOptions<RabbitMqSettings> settings,
        IAdoptableAnimalViewRepository viewRepository,
        ILogger<AnimalEventsConsumerWorker> logger)
    {
        _settings = settings.Value;
        _viewRepository = viewRepository;
        _logger = logger;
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
        channel.ExchangeDeclare(AnimalEventsConstants.ExchangeName, ExchangeType.Topic, durable: true);
        channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
        channel.QueueBind(QueueName, AnimalEventsConstants.ExchangeName, AnimalEventsConstants.StatusChangedRoutingKey);
        channel.QueueBind(QueueName, AnimalEventsConstants.ExchangeName, AnimalEventsConstants.RegisteredRoutingKey);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var routingKey = ea.RoutingKey;

                if (routingKey == AnimalEventsConstants.RegisteredRoutingKey)
                {
                    var evt = JsonSerializer.Deserialize<AnimalRegisteredEvent>(json);
                    if (evt != null)
                        await HandleRegisteredAsync(evt, CancellationToken.None);
                }
                else if (routingKey == AnimalEventsConstants.StatusChangedRoutingKey)
                {
                    var evt = JsonSerializer.Deserialize<AnimalStatusChangedEvent>(json);
                    if (evt != null)
                        await HandleStatusChangedAsync(evt, CancellationToken.None);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to process animal event");
            }
        };
        channel.BasicConsume(QueueName, autoAck: true, consumer: consumer);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task HandleRegisteredAsync(AnimalRegisteredEvent evt, CancellationToken ct)
    {
        var view = new AdoptableAnimalView
        {
            AnimalId = evt.AnimalId,
            Name = evt.Name,
            Species = evt.Species,
            Breed = evt.Breed,
            BirthDate = evt.BirthDate?.ToDateTime(TimeOnly.MinValue),
            Description = evt.Description,
            PhotoUrl = evt.PhotoUrl,
            UpdatedAt = evt.OccurredAt,
            IsAvailable = true
        };
        await _viewRepository.UpsertAsync(view, ct);
        _logger.LogDebug("Upserted adoptable view for animal {AnimalId}", evt.AnimalId);
    }

    private async Task HandleStatusChangedAsync(AnimalStatusChangedEvent evt, CancellationToken ct)
    {
        var isAvailable = evt.NewStatusType == "Shelter";
        var existing = await _viewRepository.GetByAnimalIdAsync(evt.AnimalId, ct);
        if (existing != null)
        {
            existing.IsAvailable = isAvailable;
            existing.UpdatedAt = evt.OccurredAt;
            await _viewRepository.UpsertAsync(existing, ct);
        }
        else if (!isAvailable)
            await _viewRepository.SetUnavailableAsync(evt.AnimalId, ct);
        else
            _logger.LogWarning("Adoptable view for animal {AnimalId} does not exist; cannot update status to Shelter", evt.AnimalId);
    }
}
