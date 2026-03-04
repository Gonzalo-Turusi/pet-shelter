namespace PetShelter.Contracts.Messaging;

public static class AnimalEventsConstants
{
    public const string ExchangeName = "animal-events";
    public const string StatusChangedRoutingKey = "animal.status.changed";
    public const string RegisteredRoutingKey = "animal.registered";
}
