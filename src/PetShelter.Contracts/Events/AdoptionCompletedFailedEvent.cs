namespace PetShelter.Contracts.Events;

/// <summary>
/// Published when processing AdoptionCompleted failed after all retries (compensation). ShelterAdoption consumes to revert adoption state.
/// </summary>
public record AdoptionCompletedFailedEvent(
    Guid EventId,
    Guid AnimalId,
    Guid AdoptionId,
    string Reason,
    DateTime FailedAt);
