namespace ShelterAdoption.Application;

public record OutboxEntry(string EventType, string Payload);
