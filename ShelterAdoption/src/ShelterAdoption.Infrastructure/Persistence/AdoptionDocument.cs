using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ShelterAdoption.Infrastructure.Persistence;

public class AdoptionDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    [BsonElement("animalId")]
    public Guid AnimalId { get; set; }

    [BsonElement("personId")]
    public Guid PersonId { get; set; }

    [BsonElement("status")]
    public string Status { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; }

    [BsonElement("completedAt")]
    public DateTime? CompletedAt { get; set; }

    [BsonElement("revertedAt")]
    public DateTime? RevertedAt { get; set; }
}
