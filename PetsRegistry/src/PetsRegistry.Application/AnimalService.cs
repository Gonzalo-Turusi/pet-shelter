using System.Text.Json;
using PetShelter.Contracts.Events;
using PetsRegistry.Application.Dto;
using PetsRegistry.Domain.Entities;
using PetsRegistry.Domain.Status;
using PetsRegistry.Domain.ValueObjects;

namespace PetsRegistry.Application;

public class AnimalService
{
    private readonly IAnimalRepository _repository;

    public AnimalService(IAnimalRepository repository)
    {
        _repository = repository;
    }

    public async Task<AnimalResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var animal = await _repository.GetByIdAsync(id, ct);
        return animal != null ? ToResponse(animal) : null;
    }

    public async Task<PagedResult<AnimalResponse>> ListAsync(AnimalFilter filter, int skip, int take, CancellationToken ct = default)
    {
        var animals = await _repository.ListAsync(filter, skip, take, ct);
        var total = await _repository.CountAsync(filter, ct);
        var items = animals.Select(ToResponse).ToList();
        return new PagedResult<AnimalResponse>(items, total, skip, take);
    }

    public async Task<AnimalResponse> CreateDogAsync(CreateDogRequest request, CancellationToken ct = default)
    {
        var id = AnimalId.New();
        var microchip = ToMicrochip(request.Microchip);
        var status = new ShelterStatus(DateTime.UtcNow);
        var dog = new Dog(
            id, request.Name, request.Breed, request.BirthDate, status, microchip,
            null, request.Description, request.PhotoUrl, request.Neutered, request.TrainingLevel);
        var evt = new AnimalRegisteredEvent(
            EventId: Guid.NewGuid(),
            OccurredAt: DateTime.UtcNow,
            AnimalId: id.Value,
            Name: dog.Name,
            Species: "Dog",
            Breed: dog.Breed.ToString(),
            BirthDate: dog.BirthDate,
            Description: dog.Description,
            PhotoUrl: dog.PhotoUrl);
        var payload = JsonSerializer.Serialize(evt);
        await _repository.AddWithOutboxAsync(dog, new OutboxEntry("AnimalRegistered", payload), ct);
        return ToResponse(dog);
    }

    public async Task<AnimalResponse> CreateCatAsync(CreateCatRequest request, CancellationToken ct = default)
    {
        var id = AnimalId.New();
        var microchip = ToMicrochip(request.Microchip);
        var status = new ShelterStatus(DateTime.UtcNow);
        var cat = new Cat(
            id, request.Name, request.Breed, request.BirthDate, status, microchip,
            null, request.Description, request.PhotoUrl, request.Neutered, request.IndoorOnly);
        var evt = new AnimalRegisteredEvent(
            EventId: Guid.NewGuid(),
            OccurredAt: DateTime.UtcNow,
            AnimalId: id.Value,
            Name: cat.Name,
            Species: "Cat",
            Breed: cat.Breed.ToString(),
            BirthDate: cat.BirthDate,
            Description: cat.Description,
            PhotoUrl: cat.PhotoUrl);
        var payload = JsonSerializer.Serialize(evt);
        await _repository.AddWithOutboxAsync(cat, new OutboxEntry("AnimalRegistered", payload), ct);
        return ToResponse(cat);
    }

    public async Task<AnimalResponse> CreateBirdAsync(CreateBirdRequest request, CancellationToken ct = default)
    {
        var id = AnimalId.New();
        var microchip = ToMicrochip(request.Microchip);
        var status = new ShelterStatus(DateTime.UtcNow);
        var bird = new Bird(
            id, request.Name, request.Breed, request.BirthDate, status, microchip,
            null, request.Description, request.PhotoUrl, request.CageRequirements);
        var evt = new AnimalRegisteredEvent(
            EventId: Guid.NewGuid(),
            OccurredAt: DateTime.UtcNow,
            AnimalId: id.Value,
            Name: bird.Name,
            Species: "Bird",
            Breed: bird.Breed.ToString(),
            BirthDate: bird.BirthDate,
            Description: bird.Description,
            PhotoUrl: bird.PhotoUrl);
        var payload = JsonSerializer.Serialize(evt);
        await _repository.AddWithOutboxAsync(bird, new OutboxEntry("AnimalRegistered", payload), ct);
        return ToResponse(bird);
    }

    public async Task<AnimalResponse?> UpdateDogAsync(Guid id, UpdateDogRequest request, CancellationToken ct = default)
    {
        var animal = await _repository.GetByIdAsync(id, ct);
        if (animal is not Dog dog) return null;
        dog.UpdateDogInfo(request.Name, request.Breed, request.BirthDate, request.Description, request.PhotoUrl, request.Neutered, request.TrainingLevel);
        await _repository.UpdateAsync(dog, ct);
        return ToResponse(dog);
    }

    public async Task<AnimalResponse?> UpdateCatAsync(Guid id, UpdateCatRequest request, CancellationToken ct = default)
    {
        var animal = await _repository.GetByIdAsync(id, ct);
        if (animal is not Cat cat) return null;
        cat.UpdateCatInfo(request.Name, request.Breed, request.BirthDate, request.Description, request.PhotoUrl, request.Neutered, request.IndoorOnly);
        await _repository.UpdateAsync(cat, ct);
        return ToResponse(cat);
    }

    public async Task<AnimalResponse?> UpdateBirdAsync(Guid id, UpdateBirdRequest request, CancellationToken ct = default)
    {
        var animal = await _repository.GetByIdAsync(id, ct);
        if (animal is not Bird bird) return null;
        bird.UpdateBirdInfo(request.Name, request.Breed, request.BirthDate, request.Description, request.PhotoUrl, request.CageRequirements);
        await _repository.UpdateAsync(bird, ct);
        return ToResponse(bird);
    }

    /// <summary>Sets or updates the animal's microchip. Use this endpoint instead of including microchip in update animal.</summary>
    public async Task<AnimalResponse?> SetMicrochipAsync(Guid id, MicrochipRequest request, CancellationToken ct = default)
    {
        var animal = await _repository.GetByIdAsync(id, ct);
        if (animal == null) return null;
        animal.SetMicrochip(MicrochipInfo.Create(request.Brand, request.Id, request.InstalledAt));
        await _repository.UpdateAsync(animal, ct);
        return ToResponse(animal);
    }

    public async Task<AnimalResponse?> ChangeStatusAsync(Guid id, ChangeStatusRequest request, CancellationToken ct = default)
    {
        var animal = await _repository.GetByIdAsync(id, ct);
        if (animal == null) return null;
        var previousStatusType = animal.Status.Type;
        var endedSponsorIds = animal.Status is ShelterStatus
            ? animal.Sponsors.Where(s => s.EndedAt == null).Select(s => s.SponsorId.Value).ToList()
            : (IReadOnlyList<Guid>?)null;

        var newStatus = request.ToDomainStatus();
        animal.ChangeStatus(newStatus);

        var evt = new AnimalStatusChangedEvent(
            EventType: "AnimalStatusChanged",
            SchemaVersion: 1,
            EventId: Guid.NewGuid(),
            OccurredAt: DateTime.UtcNow,
            AnimalId: id,
            PreviousStatusType: previousStatusType,
            NewStatusType: newStatus.Type,
            NewOwnerId: animal.CurrentOwnerId?.Value,
            EndedSponsorIds: endedSponsorIds?.Count > 0 ? endedSponsorIds : null);
        var payload = JsonSerializer.Serialize(evt);
        var outboxEntry = new OutboxEntry("AnimalStatusChanged", payload);
        await _repository.UpdateWithOutboxAsync(animal, outboxEntry, ct);

        return ToResponse(animal);
    }

    /// <summary>Adds a sponsor. Animal must be in Shelter status.</summary>
    public async Task<AnimalResponse?> AddSponsorAsync(Guid animalId, AddSponsorRequest request, CancellationToken ct = default)
    {
        var animal = await _repository.GetByIdAsync(animalId, ct);
        if (animal == null) return null;
        var startedAt = request.StartedAt ?? DateTime.UtcNow;
        animal.AddSponsor(PersonId.From(request.SponsorId), startedAt);
        await _repository.UpdateAsync(animal, ct);
        return ToResponse(animal);
    }

    /// <summary>Ends the sponsorship for the given person. Animal must be in Shelter status.</summary>
    public async Task<AnimalResponse?> EndSponsorshipAsync(Guid animalId, Guid sponsorId, EndSponsorshipRequest request, CancellationToken ct = default)
    {
        var animal = await _repository.GetByIdAsync(animalId, ct);
        if (animal == null) return null;
        var endedAt = request.EndedAt ?? DateTime.UtcNow;
        animal.EndSponsorship(PersonId.From(sponsorId), endedAt);
        await _repository.UpdateAsync(animal, ct);
        return ToResponse(animal);
    }

    private static MicrochipInfo? ToMicrochip(MicrochipRequest? r) =>
        r != null ? MicrochipInfo.Create(r.Brand, r.Id, r.InstalledAt) : null;

    private static AnimalResponse ToResponse(Animal animal)
    {
        var (species, breed, neutered, trainingLevel, indoorOnly, cageRequirements) = animal switch
        {
            Dog d => ("Dog", d.Breed.ToString(), d.Neutered, d.TrainingLevel?.ToString(), (bool?)null, (string?)null),
            Cat c => ("Cat", c.Breed.ToString(), c.Neutered, null, c.IndoorOnly, null),
            Bird b => ("Bird", b.Breed.ToString(), null, null, null, b.CageRequirements),
            _ => ("Unknown", "", null, null, null, null)
        };

        var status = ToStatusResponse(animal.Status);
        var microchip = animal.Microchip != null
            ? new MicrochipResponse(animal.Microchip.Brand, animal.Microchip.Id, animal.Microchip.InstalledAt)
            : null;
        var sponsors = animal.Sponsors.Select(s => new SponsorResponse(s.SponsorId.Value, s.StartedAt, s.EndedAt)).ToList();

        return new AnimalResponse(
            animal.Id.Value, species, animal.Name, breed, animal.BirthDate, animal.Age,
            status, microchip, animal.CurrentOwnerId?.Value, animal.Description, animal.PhotoUrl,
            neutered, trainingLevel, indoorOnly, cageRequirements,
            sponsors,
            animal.RegisteredAt, animal.UpdatedAt);
    }

    private static StatusResponse ToStatusResponse(PetsRegistry.Domain.Status.AnimalStatus s)
    {
        return s switch
        {
            ShelterStatus x => new StatusResponse("Shelter", x.EnteredAt, null, null, null, null),
            AdoptedStatus x => new StatusResponse("Adopted", null, x.AdoptedAt, null, null, x.OwnerId.Value),
            ExternalOwnedStatus x => new StatusResponse("ExternalOwned", null, null, x.AcquiredAt, null, x.OwnerId.Value),
            DeceasedStatus x => new StatusResponse("Deceased", null, null, null, x.DeceasedAt, null),
            _ => new StatusResponse("Unknown", null, null, null, null, null)
        };
    }
}
