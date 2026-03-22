namespace PetShelter.Contracts.Messaging;

public static class IdentityEventsConstants
{
    public const string ExchangeName = "identity-events";
    public const string PersonRegisteredRoutingKey = "person.registered";
    public const string PersonUpdatedRoutingKey = "person.updated";
}
