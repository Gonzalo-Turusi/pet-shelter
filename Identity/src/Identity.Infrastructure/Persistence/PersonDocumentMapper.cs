using Identity.Domain;
using Identity.Domain.ValueObjects;

namespace Identity.Infrastructure.Persistence;

internal static class PersonDocumentMapper
{
    public static PersonDocument ToDocument(Person person) => new()
    {
        Id = person.Id.Value,
        Email = person.Email,
        FullName = person.FullName,
        CreatedAt = person.CreatedAt,
        UpdatedAt = person.UpdatedAt
    };

    public static Person ToDomain(PersonDocument doc) => Person.Load(
        PersonId.From(doc.Id),
        doc.Email,
        doc.FullName,
        doc.CreatedAt,
        doc.UpdatedAt);
}
