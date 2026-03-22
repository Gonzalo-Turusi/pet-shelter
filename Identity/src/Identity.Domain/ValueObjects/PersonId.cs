namespace Identity.Domain.ValueObjects;

public readonly record struct PersonId(Guid Value)
{
    public static PersonId From(Guid value) => new(value);
    public static PersonId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
