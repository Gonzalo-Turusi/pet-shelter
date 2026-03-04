using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Bson;
using MongoDB.Driver;
using ShelterAdoption.Infrastructure;

namespace ShelterAdoption.Api.Health;

/// <summary>
/// Custom MongoDB health check using the app's IMongoClient (avoids version conflict with AspNetCore.HealthChecks.MongoDb).
/// </summary>
public class MongoDbHealthCheck : IHealthCheck
{
    private readonly IMongoClient _client;

    public MongoDbHealthCheck(IMongoClient client)
    {
        _client = client;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var db = _client.GetDatabase("admin");
            await db.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: cancellationToken);
            return HealthCheckResult.Healthy("MongoDB is reachable");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("MongoDB check failed", ex);
        }
    }
}
