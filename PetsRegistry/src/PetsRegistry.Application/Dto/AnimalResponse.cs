namespace PetsRegistry.Application.Dto;

public record AnimalResponse(
    Guid Id,
    string Species,
    string Name,
    string Breed,
    DateOnly? BirthDate,
    int? Age,
    StatusResponse Status,
    MicrochipResponse? Microchip,
    Guid? CurrentOwnerId,
    string? Description,
    string? PhotoUrl,
    bool? Neutered,
    string? TrainingLevel,
    bool? IndoorOnly,
    string? CageRequirements,
    IReadOnlyList<SponsorResponse> Sponsors,
    DateTime RegisteredAt,
    DateTime UpdatedAt);

public record SponsorResponse(Guid SponsorId, DateTime StartedAt, DateTime? EndedAt);

public record StatusResponse(string Type, DateTime? EnteredAt, DateTime? AdoptedAt, DateTime? AcquiredAt, DateTime? DeceasedAt, Guid? OwnerId);

public record MicrochipResponse(string Brand, string Id, DateTime InstalledAt);
