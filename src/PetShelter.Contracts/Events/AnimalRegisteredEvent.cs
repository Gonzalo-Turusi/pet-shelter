namespace PetShelter.Contracts.Events;

/// <summary>
/// Published when a new animal is registered in the shelter. Consumers can build read models (e.g. adoptables list).
/// </summary>
public record AnimalRegisteredEvent(
    Guid EventId,
    DateTime OccurredAt,
    Guid AnimalId,
    string Name,
    string Species,
    string Breed,
    DateOnly? BirthDate,
    string? Description,
    string? PhotoUrl);
