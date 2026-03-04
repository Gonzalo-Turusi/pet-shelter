using ShelterAdoption.Domain;

namespace ShelterAdoption.Application;

public interface IAdoptableAnimalViewRepository
{
    Task<IReadOnlyList<AdoptableAnimalView>> ListAdoptableAsync(int skip, int take, CancellationToken ct = default);
    Task<AdoptableAnimalView?> GetByAnimalIdAsync(Guid animalId, CancellationToken ct = default);
    Task UpsertAsync(AdoptableAnimalView view, CancellationToken ct = default);
    Task SetUnavailableAsync(Guid animalId, CancellationToken ct = default);
}
