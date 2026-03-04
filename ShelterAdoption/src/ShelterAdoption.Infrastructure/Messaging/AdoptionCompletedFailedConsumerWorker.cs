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

namespace ShelterAdoption.Infrastructure.Messaging;

public class AdoptionCompletedFailedConsumerWorker : BackgroundService
{
    private readonly RabbitMqSettings _settings;
    private readonly IAdoptionRepository _adoptionRepository;
    private readonly ILogger<AdoptionCompletedFailedConsumerWorker> _logger;
    private const string QueueName = "shelteradoption.adoption.completed.failed";

    public AdoptionCompletedFailedConsumerWorker(
        IOptions<RabbitMqSettings> settings,
        IAdoptionRepository adoptionRepository,
        ILogger<AdoptionCompletedFailedConsumerWorker> logger)
    {
        _settings = settings.Value;
        _adoptionRepository = adoptionRepository;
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
        channel.ExchangeDeclare(AdoptionEventsConstants.ExchangeName, ExchangeType.Topic, durable: true);
        channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
        channel.QueueBind(QueueName, AdoptionEventsConstants.ExchangeName, AdoptionEventsConstants.AdoptionCompletedFailedRoutingKey);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var evt = JsonSerializer.Deserialize<AdoptionCompletedFailedEvent>(json);
                if (evt != null)
                {
                    var adoption = await _adoptionRepository.GetByIdAsync(evt.AdoptionId, CancellationToken.None);
                    if (adoption != null && adoption.Status == ShelterAdoption.Domain.AdoptionStatus.Completed)
                    {
                        adoption.MarkReverted(evt.FailedAt);
                        await _adoptionRepository.UpdateAsync(adoption, CancellationToken.None);
                        _logger.LogInformation("Reverted adoption {AdoptionId} for animal {AnimalId}", evt.AdoptionId, evt.AnimalId);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to process AdoptionCompletedFailed");
            }
        };
        channel.BasicConsume(QueueName, autoAck: true, consumer: consumer);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
