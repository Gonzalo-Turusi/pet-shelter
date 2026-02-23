namespace PetsRegistry.Domain.Status;

public sealed record ExternalOwnedStatus(DateTime? AcquiredAt, ValueObjects.PersonId OwnerId) : AnimalStatus
{
    public override string Type => "ExternalOwned";
}
