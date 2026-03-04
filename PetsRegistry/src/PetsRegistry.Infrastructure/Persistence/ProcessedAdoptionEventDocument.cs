using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PetsRegistry.Infrastructure.Persistence;

public class ProcessedAdoptionEventDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid EventId { get; set; }

    [BsonElement("processedAt")]
    public DateTime ProcessedAt { get; set; }
}
