namespace PetShelter.Contracts.Events;

/// <summary>
/// Published when an animal's status changes (Shelter, Adopted, ExternalOwned, Deceased).
/// Schema version for evolution. SponsorIds are included when status changes away from Shelter.
/// </summary>
public record AnimalStatusChangedEvent(
    string EventType,
    int SchemaVersion,
    Guid EventId,
    DateTime OccurredAt,
    Guid AnimalId,
    string PreviousStatusType,
    string NewStatusType,
    Guid? NewOwnerId,
    IReadOnlyList<Guid>? EndedSponsorIds);
