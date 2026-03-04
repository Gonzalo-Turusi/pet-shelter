namespace PetShelter.Contracts.Messaging;

public interface IEventPublisher
{
    Task PublishAsync<T>(string topic, string routingKey, T payload, CancellationToken ct = default)
        where T : class;

    /// <summary>Publishes a raw JSON payload (e.g. from outbox) without serializing.</summary>
    Task PublishRawAsync(string exchange, string routingKey, string jsonPayload, CancellationToken ct = default);
}
