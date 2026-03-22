using MediatR;

namespace Identity.Application.GetPerson;

public class GetPersonHandler : IRequestHandler<GetPersonQuery, GetPersonResult?>
{
    private readonly IPersonRepository _repository;

    public GetPersonHandler(IPersonRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetPersonResult?> Handle(GetPersonQuery request, CancellationToken cancellationToken)
    {
        var person = await _repository.GetByIdAsync(request.PersonId, cancellationToken);
        if (person == null) return null;
        return new GetPersonResult(
            person.Id.Value,
            person.Email,
            person.FullName,
            person.CreatedAt);
    }
}
