using MongoDB.Driver;
using ShelterAdoption.Application;

namespace ShelterAdoption.Infrastructure.Outbox;

/// <summary>
/// Writes outbox entries. Use <see cref="AddEntryAsync"/> within a transaction; use <see cref="AddEntryStandaloneAsync"/> when not.
/// </summary>
public interface IOutboxWriter
{
    /// <summary>Adds an entry within the given transaction. <paramref name="session"/> must not be null.</summary>
    Task AddEntryAsync(OutboxEntry entry, IClientSessionHandle session, CancellationToken ct = default);

    /// <summary>Adds an entry without a transaction (single insert). Use when no cross-collection atomicity is needed.</summary>
    Task AddEntryStandaloneAsync(OutboxEntry entry, CancellationToken ct = default);
}
