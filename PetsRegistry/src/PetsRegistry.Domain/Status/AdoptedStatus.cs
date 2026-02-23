namespace PetsRegistry.Domain.Status;

public sealed record AdoptedStatus(DateTime AdoptedAt, ValueObjects.PersonId OwnerId) : AnimalStatus
{
    public override string Type => "Adopted";
}
