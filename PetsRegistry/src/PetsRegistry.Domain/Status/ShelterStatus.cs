namespace PetsRegistry.Domain.Status;

public sealed record ShelterStatus(DateTime EnteredAt) : AnimalStatus
{
    public override string Type => "Shelter";
}
