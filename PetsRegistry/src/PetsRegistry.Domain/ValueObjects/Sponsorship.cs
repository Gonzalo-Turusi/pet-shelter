namespace PetsRegistry.Domain.ValueObjects;

/// <summary>
/// Represents a person sponsoring an animal that lives in the shelter.
/// StartedAt is when the sponsorship began; EndedAt is when it ended (null = still active).
/// </summary>
public sealed record Sponsorship(PersonId SponsorId, DateTime StartedAt, DateTime? EndedAt);
