using ShelterAdoption.Domain;

namespace ShelterAdoption.Application;

public interface IAdoptionRepository
{
    Task<Adoption?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Adoption?> GetByAnimalAndPersonAsync(Guid animalId, Guid personId, CancellationToken ct = default);
    Task AddAsync(Adoption adoption, CancellationToken ct = default);
    Task UpdateAsync(Adoption adoption, CancellationToken ct = default);
    /// <summary>Persists adoption and outbox entry in a single transaction.</summary>
    Task SaveAdoptionWithOutboxAsync(Adoption adoption, OutboxEntry outboxEntry, CancellationToken ct = default);
}
