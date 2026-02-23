namespace PetShelter.Contracts.Messaging;

public interface IEventPublisher
{
    Task PublishAsync<T>(string topic, string routingKey, T payload, CancellationToken ct = default)
        where T : class;
}
