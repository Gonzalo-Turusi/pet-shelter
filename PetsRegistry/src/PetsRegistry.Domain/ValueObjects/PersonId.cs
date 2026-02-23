namespace PetsRegistry.Domain.ValueObjects;

public readonly record struct PersonId(Guid Value)
{
    public static PersonId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
