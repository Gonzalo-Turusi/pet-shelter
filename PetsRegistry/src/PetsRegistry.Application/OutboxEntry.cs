namespace PetsRegistry.Application;

/// <summary>Entry to be written to the outbox in the same transaction as the domain write.</summary>
public record OutboxEntry(string EventType, string Payload);
