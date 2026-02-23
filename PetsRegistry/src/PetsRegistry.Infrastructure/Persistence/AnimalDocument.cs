using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PetsRegistry.Infrastructure.Persistence;

[BsonIgnoreExtraElements]
public class AnimalDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    [BsonElement("species")]
    public string Species { get; set; } = string.Empty; // "Dog", "Cat", "Bird"

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("breed")]
    public string Breed { get; set; } = string.Empty; // Enum name as string

    [BsonElement("birthDate")]
    [BsonRepresentation(BsonType.String)]
    public DateOnly? BirthDate { get; set; }

    [BsonElement("status")]
    public StatusDocument Status { get; set; } = null!;

    [BsonElement("microchip")]
    public MicrochipDocument? Microchip { get; set; }

    [BsonElement("currentOwnerId")]
    [BsonRepresentation(BsonType.String)]
    public Guid? CurrentOwnerId { get; set; }

    [BsonElement("description")]
    public string? Description { get; set; }

    [BsonElement("photoUrl")]
    public string? PhotoUrl { get; set; }

    [BsonElement("neutered")]
    public bool? Neutered { get; set; }

    [BsonElement("trainingLevel")]
    public string? TrainingLevel { get; set; }

    [BsonElement("indoorOnly")]
    public bool? IndoorOnly { get; set; }

    [BsonElement("cageRequirements")]
    public string? CageRequirements { get; set; }

    [BsonElement("sponsors")]
    public List<SponsorDocument> Sponsors { get; set; } = new();

    [BsonElement("registeredAt")]
    public DateTime RegisteredAt { get; set; }

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class StatusDocument
{
    [BsonElement("type")]
    public string Type { get; set; } = string.Empty;

    [BsonElement("enteredAt")]
    public DateTime? EnteredAt { get; set; }

    [BsonElement("adoptedAt")]
    public DateTime? AdoptedAt { get; set; }

    [BsonElement("acquiredAt")]
    public DateTime? AcquiredAt { get; set; }

    [BsonElement("deceasedAt")]
    public DateTime? DeceasedAt { get; set; }

    [BsonElement("ownerId")]
    [BsonRepresentation(BsonType.String)]
    public Guid? OwnerId { get; set; }
}

public class SponsorDocument
{
    [BsonElement("sponsorId")]
    [BsonRepresentation(BsonType.String)]
    public Guid SponsorId { get; set; }

    [BsonElement("startedAt")]
    public DateTime StartedAt { get; set; }

    [BsonElement("endedAt")]
    public DateTime? EndedAt { get; set; }
}

public class MicrochipDocument
{
    [BsonElement("brand")]
    public string Brand { get; set; } = string.Empty;

    [BsonElement("id")]
    public string Id { get; set; } = string.Empty;

    [BsonElement("installedAt")]
    public DateTime InstalledAt { get; set; }
}
