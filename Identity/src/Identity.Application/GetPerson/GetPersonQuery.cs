using Identity.Domain.ValueObjects;
using MediatR;

namespace Identity.Application.GetPerson;

public record GetPersonQuery(PersonId PersonId) : IRequest<GetPersonResult?>;

public record GetPersonResult(Guid PersonId, string Email, string? FullName, DateTime CreatedAt);
