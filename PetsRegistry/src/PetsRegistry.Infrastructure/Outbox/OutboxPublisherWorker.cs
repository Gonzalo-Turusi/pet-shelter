using System.Collections.Frozen;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using PetShelter.Contracts.Messaging;
using PetsRegistry.Infrastructure.Persistence;

namespace PetsRegistry.Infrastructure.Outbox;

public class OutboxPublisherWorker : BackgroundService
{
    private readonly MongoOutboxStore _store;
    private readonly IEventPublisher _publisher;
    private readonly OutboxSettings _settings;
    private readonly ILogger<OutboxPublisherWorker> _logger;

    private static readonly FrozenDictionary<string, (string Exchange, string RoutingKey)> EventRouting = new Dictionary<string, (string, string)>
    {
        ["AnimalRegistered"] = (AnimalEventsConstants.ExchangeName, AnimalEventsConstants.RegisteredRoutingKey),
        ["AnimalStatusChanged"] = (AnimalEventsConstants.ExchangeName, AnimalEventsConstants.StatusChangedRoutingKey),
        ["AdoptionCompletedFailed"] = (AdoptionEventsConstants.ExchangeName, AdoptionEventsConstants.AdoptionCompletedFailedRoutingKey)
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public OutboxPublisherWorker(
        MongoOutboxStore store,
        IEventPublisher publisher,
        IOptions<OutboxSettings> settings,
        ILogger<OutboxPublisherWorker> logger)
    {
        _store = store;
        _publisher = publisher;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox publisher worker started");
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var pending = await _store.GetPendingAsync(50, stoppingToken);
                if (pending.Count > 0)
                    _logger.LogInformation("Outbox: found {Count} pending message(s)", pending.Count);
                foreach (var doc in pending)
                {
                    if (!EventRouting.TryGetValue(doc.EventType, out var route))
                    {
                        _logger.LogWarning("Unknown outbox event type {EventType}, skipping", doc.EventType);
                        await _store.MarkFailedAsync(doc.Id, $"Unknown event type: {doc.EventType}", doc.RetryCount + 1, stoppingToken);
                        continue;
                    }
                    try
                    {
                        await _publisher.PublishRawAsync(route.Exchange, route.RoutingKey, doc.Payload, stoppingToken);
                        await _store.MarkSentAsync(doc.Id, stoppingToken);
                        _logger.LogInformation("Outbox: published {EventType} (id={Id}) to {Exchange}/{RoutingKey}", doc.EventType, doc.Id, route.Exchange, route.RoutingKey);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to publish outbox {Id} ({EventType})", doc.Id, doc.EventType);
                        await _store.MarkFailedAsync(doc.Id, ex.Message, doc.RetryCount + 1, stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox publisher loop error");
            }

            await Task.Delay(TimeSpan.FromSeconds(_settings.PublisherIntervalSeconds), stoppingToken);
        }
    }
}
