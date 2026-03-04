using MediatR;
using ShelterAdoption.Domain;

namespace ShelterAdoption.Application.GetAdoptableAnimals;

public record GetAdoptableAnimalsQuery(int Skip = 0, int Take = 20) : IRequest<GetAdoptableAnimalsResult>;

public record GetAdoptableAnimalsResult(IReadOnlyList<AdoptableAnimalView> Items, int Total);
