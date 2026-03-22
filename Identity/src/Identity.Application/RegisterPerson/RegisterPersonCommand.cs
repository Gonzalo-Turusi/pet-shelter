using Identity.Domain.ValueObjects;
using MediatR;

namespace Identity.Application.RegisterPerson;

public record RegisterPersonCommand(PersonId PersonId, string Email, string? FullName) : IRequest<RegisterPersonResult>;

public record RegisterPersonResult(PersonId PersonId);
