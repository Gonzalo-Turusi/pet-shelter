using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ShelterAdoption.Infrastructure.Persistence;

public class AdoptableAnimalViewDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid AnimalId { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("species")]
    public string Species { get; set; } = string.Empty;

    [BsonElement("breed")]
    public string Breed { get; set; } = string.Empty;

    [BsonElement("birthDate")]
    public DateTime? BirthDate { get; set; }

    [BsonElement("description")]
    public string? Description { get; set; }

    [BsonElement("photoUrl")]
    public string? PhotoUrl { get; set; }

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; }

    [BsonElement("isAvailable")]
    public bool IsAvailable { get; set; } = true;
}
