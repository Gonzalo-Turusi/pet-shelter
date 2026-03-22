namespace PetShelter.Contracts.Events;

/// <summary>
/// Published when a person is registered in the Identity context. Other contexts consume to link adopters, donors, owners.
/// </summary>
public record PersonRegisteredEvent(
    Guid EventId,
    Guid PersonId,
    string Email,
    string? FullName,
    DateTime RegisteredAt);
