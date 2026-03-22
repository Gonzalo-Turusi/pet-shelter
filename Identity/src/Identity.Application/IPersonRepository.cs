using Identity.Domain;
using Identity.Domain.ValueObjects;

namespace Identity.Application;

public interface IPersonRepository
{
    Task<Person?> GetByIdAsync(PersonId id, CancellationToken ct = default);
    Task<Person?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(Person person, CancellationToken ct = default);
    Task UpdateAsync(Person person, CancellationToken ct = default);
}
