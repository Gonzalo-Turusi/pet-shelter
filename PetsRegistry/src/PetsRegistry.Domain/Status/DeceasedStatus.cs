namespace PetsRegistry.Domain.Status;

public sealed record DeceasedStatus(DateTime DeceasedAt) : AnimalStatus
{
    public override string Type => "Deceased";
}
