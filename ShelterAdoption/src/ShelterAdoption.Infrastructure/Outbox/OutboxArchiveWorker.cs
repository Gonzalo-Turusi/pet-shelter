using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ShelterAdoption.Infrastructure.Persistence;

namespace ShelterAdoption.Infrastructure.Outbox;

public class OutboxArchiveWorker : BackgroundService
{
    private readonly MongoOutboxStore _store;
    private readonly OutboxSettings _settings;
    private readonly ILogger<OutboxArchiveWorker> _logger;

    public OutboxArchiveWorker(
        MongoOutboxStore store,
        IOptions<OutboxSettings> settings,
        ILogger<OutboxArchiveWorker> logger)
    {
        _store = store;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var cutoff = DateTime.UtcNow.AddDays(-_settings.ArchiveRetentionDays);
                var old = await _store.GetSentOlderThanAsync(cutoff, 500, stoppingToken);
                if (old.Count > 0)
                {
                    await _store.ArchiveAndDeleteAsync(old, stoppingToken);
                    _logger.LogInformation("Archived {Count} outbox messages", old.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox archive loop error");
            }

            await Task.Delay(TimeSpan.FromMinutes(_settings.ArchiveIntervalMinutes), stoppingToken);
        }
    }
}
