namespace PetShelter.Contracts.Messaging;

public static class AdoptionEventsConstants
{
    public const string ExchangeName = "adoption-events";
    public const string AdoptionCompletedRoutingKey = "adoption.completed";
    public const string AdoptionCompletedFailedRoutingKey = "adoption.completed.failed";
}
