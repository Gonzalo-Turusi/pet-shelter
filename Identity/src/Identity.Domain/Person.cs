using Identity.Domain.ValueObjects;

namespace Identity.Domain;

public class Person
{
    public PersonId Id { get; private set; }
    public string Email { get; private set; } = "";
    public string? FullName { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Person() { }

    public static Person Create(PersonId id, string email, string? fullName = null)
    {
        return new Person
        {
            Id = id,
            Email = email,
            FullName = fullName,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>Hydrates from persistence (e.g. MongoDB).</summary>
    public static Person Load(PersonId id, string email, string? fullName, DateTime createdAt, DateTime? updatedAt)
    {
        return new Person
        {
            Id = id,
            Email = email,
            FullName = fullName,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };
    }

    public void Update(string? email = null, string? fullName = null)
    {
        if (email != null) Email = email;
        if (fullName != null) FullName = fullName;
        UpdatedAt = DateTime.UtcNow;
    }
}
