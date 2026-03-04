using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ShelterAdoption.Infrastructure.Persistence;

public class OutboxArchiveDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    [BsonElement("eventType")]
    public string EventType { get; set; } = string.Empty;

    [BsonElement("payload")]
    public string Payload { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; }

    [BsonElement("sentAt")]
    public DateTime? SentAt { get; set; }

    [BsonElement("error")]
    public string? Error { get; set; }

    [BsonElement("retryCount")]
    public int RetryCount { get; set; }

    [BsonElement("archivedAt")]
    public DateTime ArchivedAt { get; set; }
}
