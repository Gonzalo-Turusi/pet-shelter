namespace PetsRegistry.Domain.ValueObjects;

public readonly record struct AnimalId(Guid Value)
{
    public static AnimalId New() => new(Guid.NewGuid());

    public static AnimalId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
