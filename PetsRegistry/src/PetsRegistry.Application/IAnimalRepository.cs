using PetsRegistry.Domain.Entities;

namespace PetsRegistry.Application;

public interface IAnimalRepository
{
    Task<Animal?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Animal>> ListAsync(AnimalFilter filter, int skip, int take, CancellationToken ct = default);
    Task<int> CountAsync(AnimalFilter filter, CancellationToken ct = default);
    Task AddAsync(Animal animal, CancellationToken ct = default);
    /// <summary>Inserts the animal and writes the event to the outbox in a single transaction.</summary>
    Task AddWithOutboxAsync(Animal animal, OutboxEntry outboxEntry, CancellationToken ct = default);
    Task UpdateAsync(Animal animal, CancellationToken ct = default);
    /// <summary>Updates the animal and writes the event to the outbox in a single transaction.</summary>
    Task UpdateWithOutboxAsync(Animal animal, OutboxEntry outboxEntry, CancellationToken ct = default);
}

public record AnimalFilter(
    string? StatusType = null,
    string? Species = null,
    Guid? CurrentOwnerId = null);
