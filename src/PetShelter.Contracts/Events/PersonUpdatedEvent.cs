namespace PetShelter.Contracts.Events;

/// <summary>
/// Published when a person's profile is updated in the Identity context.
/// </summary>
public record PersonUpdatedEvent(
    Guid EventId,
    Guid PersonId,
    string? Email,
    string? FullName,
    DateTime UpdatedAt);
