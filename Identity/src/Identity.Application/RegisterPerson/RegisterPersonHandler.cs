using Identity.Domain;
using Identity.Domain.ValueObjects;
using MediatR;
using PetShelter.Contracts.Events;
using PetShelter.Contracts.Messaging;

namespace Identity.Application.RegisterPerson;

public class RegisterPersonHandler : IRequestHandler<RegisterPersonCommand, RegisterPersonResult>
{
    private readonly IPersonRepository _repository;
    private readonly IEventPublisher _publisher;

    public RegisterPersonHandler(IPersonRepository repository, IEventPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    public async Task<RegisterPersonResult> Handle(RegisterPersonCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByEmailAsync(request.Email, cancellationToken);
        if (existing != null)
            throw new InvalidOperationException($"A person with email '{request.Email}' is already registered.");

        var id = request.PersonId;
        var person = Person.Create(id, request.Email, request.FullName);
        await _repository.AddAsync(person, cancellationToken);

        var evt = new PersonRegisteredEvent(
            EventId: Guid.NewGuid(),
            PersonId: id.Value,
            Email: person.Email,
            FullName: person.FullName,
            RegisteredAt: person.CreatedAt);
        await _publisher.PublishAsync(
            IdentityEventsConstants.ExchangeName,
            IdentityEventsConstants.PersonRegisteredRoutingKey,
            evt,
            cancellationToken);

        return new RegisterPersonResult(id);
    }
}
