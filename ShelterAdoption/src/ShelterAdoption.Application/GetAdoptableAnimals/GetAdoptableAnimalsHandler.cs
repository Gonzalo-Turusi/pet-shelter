using MediatR;

namespace ShelterAdoption.Application.GetAdoptableAnimals;

public class GetAdoptableAnimalsHandler : IRequestHandler<GetAdoptableAnimalsQuery, GetAdoptableAnimalsResult>
{
    private readonly IAdoptableAnimalViewRepository _viewRepository;

    public GetAdoptableAnimalsHandler(IAdoptableAnimalViewRepository viewRepository)
    {
        _viewRepository = viewRepository;
    }

    public async Task<GetAdoptableAnimalsResult> Handle(GetAdoptableAnimalsQuery request, CancellationToken cancellationToken)
    {
        var items = await _viewRepository.ListAdoptableAsync(request.Skip, request.Take, cancellationToken);
        return new GetAdoptableAnimalsResult(items, items.Count);
    }
}
