namespace PetsRegistry.Domain.Status;

public abstract record AnimalStatus
{
    public abstract string Type { get; }
}
