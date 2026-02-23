using PetsRegistry.Domain.Status;
using PetsRegistry.Domain.ValueObjects;

namespace PetsRegistry.Application.Dto;

public record ChangeStatusRequest(string Type, DateTime? EnteredAt, DateTime? AdoptedAt, DateTime? AcquiredAt, DateTime? DeceasedAt, Guid? OwnerId)
{
    public AnimalStatus ToDomainStatus()
    {
        return Type switch
        {
            "Shelter" => new ShelterStatus(EnteredAt ?? DateTime.UtcNow),
            "Adopted" => new AdoptedStatus(AdoptedAt ?? DateTime.UtcNow, PersonId.From(OwnerId!.Value)),
            "ExternalOwned" => new ExternalOwnedStatus(AcquiredAt, PersonId.From(OwnerId!.Value)),
            "Deceased" => new DeceasedStatus(DeceasedAt ?? DateTime.UtcNow),
            _ => throw new ArgumentException($"Unknown status type: {Type}", nameof(Type))
        };
    }
}
