using Identity.Infrastructure;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Identity.Api.Health;

public class RabbitMqHealthCheck : IHealthCheck
{
    private readonly RabbitMqSettings _settings;

    public RabbitMqHealthCheck(IOptions<RabbitMqSettings> options)
    {
        _settings = options.Value;
        if (string.IsNullOrWhiteSpace(_settings.Host))
            throw new InvalidOperationException("RabbitMQ:Host must be configured.");
        if (string.IsNullOrWhiteSpace(_settings.UserName))
            throw new InvalidOperationException("RabbitMQ:UserName must be configured (env or User Secrets).");
        if (string.IsNullOrWhiteSpace(_settings.Password))
            throw new InvalidOperationException("RabbitMQ:Password must be configured (env or User Secrets).");
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var uri = $"amqp://{_settings.UserName}:{Uri.EscapeDataString(_settings.Password)}@{_settings.Host}:{_settings.Port}";
            var factory = new ConnectionFactory { Uri = new Uri(uri) };
            using var connection = factory.CreateConnection();
            return Task.FromResult(HealthCheckResult.Healthy("RabbitMQ is reachable"));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("RabbitMQ check failed", ex));
        }
    }
}
