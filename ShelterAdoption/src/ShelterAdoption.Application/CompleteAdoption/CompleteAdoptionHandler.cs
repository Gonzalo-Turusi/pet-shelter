using System.Text.Json;
using MediatR;
using PetShelter.Contracts.Events;
using PetShelter.Contracts.Messaging;

namespace ShelterAdoption.Application.CompleteAdoption;

public class CompleteAdoptionHandler : IRequestHandler<CompleteAdoptionCommand, CompleteAdoptionResult>
{
    private readonly IAdoptionRepository _adoptionRepository;

    public CompleteAdoptionHandler(IAdoptionRepository adoptionRepository)
    {
        _adoptionRepository = adoptionRepository;
    }

    public async Task<CompleteAdoptionResult> Handle(CompleteAdoptionCommand request, CancellationToken cancellationToken)
    {
        var existing = await _adoptionRepository.GetByAnimalAndPersonAsync(request.AnimalId, request.PersonId, cancellationToken);
        if (existing != null && existing.Status == Domain.AdoptionStatus.Completed)
            return new CompleteAdoptionResult(existing, null);

        var adoptionId = existing?.Id ?? Guid.NewGuid();
        var completedAt = DateTime.UtcNow;
        var adoption = existing ?? new Domain.Adoption(adoptionId, request.AnimalId, request.PersonId, completedAt);
        adoption.MarkCompleted(completedAt);

        var evt = new AdoptionCompletedEvent(
            EventId: Guid.NewGuid(),
            AnimalId: request.AnimalId,
            PersonId: request.PersonId,
            AdoptionId: adoption.Id,
            CompletedAt: completedAt);
        var payload = JsonSerializer.Serialize(evt);
        var outboxEntry = new OutboxEntry("AdoptionCompleted", payload);

        await _adoptionRepository.SaveAdoptionWithOutboxAsync(adoption, outboxEntry, cancellationToken);
        return new CompleteAdoptionResult(adoption, null);
    }
}
