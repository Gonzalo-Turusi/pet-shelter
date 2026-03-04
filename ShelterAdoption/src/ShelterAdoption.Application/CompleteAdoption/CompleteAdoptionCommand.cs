using MediatR;
using ShelterAdoption.Domain;

namespace ShelterAdoption.Application.CompleteAdoption;

public record CompleteAdoptionCommand(Guid AnimalId, Guid PersonId) : IRequest<CompleteAdoptionResult>;

public record CompleteAdoptionResult(Adoption? Adoption, string? Error);
