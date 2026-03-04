namespace PetShelter.Contracts.Events;

/// <summary>
/// Published when an adoption is completed. PetsRegistry consumes this to set animal status to Adopted and owner.
/// </summary>
public record AdoptionCompletedEvent(
    Guid EventId,
    Guid AnimalId,
    Guid PersonId,
    Guid AdoptionId,
    DateTime CompletedAt);
