using PetsRegistry.Domain.Entities;
using PetsRegistry.Domain.Enums;
using PetsRegistry.Domain.Status;
using PetsRegistry.Domain.ValueObjects;

namespace PetsRegistry.Infrastructure.Persistence;

internal static class AnimalDocumentMapper
{
    public static Animal ToDomain(AnimalDocument doc)
    {
        var id = new AnimalId(doc.Id);
        var status = ToDomainStatus(doc.Status);
        var microchip = doc.Microchip != null
            ? new MicrochipInfo(doc.Microchip.Brand, doc.Microchip.Id, doc.Microchip.InstalledAt)
            : null;
        var currentOwnerId = doc.CurrentOwnerId.HasValue ? new PersonId(doc.CurrentOwnerId.Value) : (PersonId?)null;
        var sponsors = ToSponsorships(doc.Sponsors);

        return doc.Species switch
        {
            "Dog" => new Dog(
                id, doc.Name, Enum.Parse<DogBreed>(doc.Breed), doc.BirthDate, status, microchip,
                currentOwnerId, doc.Description, doc.PhotoUrl, doc.Neutered, ToTrainingLevel(doc.TrainingLevel), sponsors),
            "Cat" => new Cat(
                id, doc.Name, Enum.Parse<CatBreed>(doc.Breed), doc.BirthDate, status, microchip,
                currentOwnerId, doc.Description, doc.PhotoUrl, doc.Neutered, doc.IndoorOnly, sponsors),
            "Bird" => new Bird(
                id, doc.Name, Enum.Parse<BirdBreed>(doc.Breed), doc.BirthDate, status, microchip,
                currentOwnerId, doc.Description, doc.PhotoUrl, doc.CageRequirements, sponsors),
            _ => throw new InvalidOperationException($"Unknown species: {doc.Species}")
        };
    }

    private static IReadOnlyList<Sponsorship> ToSponsorships(List<SponsorDocument>? list)
    {
        if (list == null || list.Count == 0) return Array.Empty<Sponsorship>();
        return list.ConvertAll(s => new Sponsorship(new PersonId(s.SponsorId), s.StartedAt, s.EndedAt));
    }

    private static TrainingLevel? ToTrainingLevel(string? value)
    {
        if (string.IsNullOrEmpty(value)) return null;
        return Enum.TryParse<TrainingLevel>(value, true, out var level) ? level : null;
    }

    private static AnimalStatus ToDomainStatus(StatusDocument s)
    {
        return s.Type switch
        {
            "Shelter" => new ShelterStatus(s.EnteredAt ?? DateTime.UtcNow),
            "Adopted" => new AdoptedStatus(s.AdoptedAt ?? DateTime.UtcNow, new PersonId(s.OwnerId!.Value)),
            "ExternalOwned" => new ExternalOwnedStatus(s.AcquiredAt, new PersonId(s.OwnerId!.Value)),
            "Deceased" => new DeceasedStatus(s.DeceasedAt ?? DateTime.UtcNow),
            _ => throw new InvalidOperationException($"Unknown status type: {s.Type}")
        };
    }

    public static AnimalDocument ToDocument(Animal animal)
    {
        var (species, breed, neutered, trainingLevel, indoorOnly, cageRequirements) = animal switch
        {
            Dog d => ("Dog", d.Breed.ToString(), d.Neutered, d.TrainingLevel?.ToString(), (bool?)null, (string?)null),
            Cat c => ("Cat", c.Breed.ToString(), c.Neutered, null, c.IndoorOnly, null),
            Bird b => ("Bird", b.Breed.ToString(), null, null, null, b.CageRequirements),
            _ => throw new InvalidOperationException($"Unknown animal type: {animal.GetType().Name}")
        };

        return new AnimalDocument
        {
            Id = animal.Id.Value,
            Species = species,
            Name = animal.Name,
            Breed = breed,
            BirthDate = animal.BirthDate,
            Status = ToStatusDocument(animal.Status),
            Microchip = animal.Microchip != null
                ? new MicrochipDocument
                {
                    Brand = animal.Microchip.Brand,
                    Id = animal.Microchip.Id,
                    InstalledAt = animal.Microchip.InstalledAt
                }
                : null,
            CurrentOwnerId = animal.CurrentOwnerId?.Value,
            Description = animal.Description,
            PhotoUrl = animal.PhotoUrl,
            Neutered = neutered,
            TrainingLevel = trainingLevel,
            IndoorOnly = indoorOnly,
            CageRequirements = cageRequirements,
            Sponsors = animal.Sponsors.Select(s => new SponsorDocument
            {
                SponsorId = s.SponsorId.Value,
                StartedAt = s.StartedAt,
                EndedAt = s.EndedAt
            }).ToList(),
            RegisteredAt = animal.RegisteredAt,
            UpdatedAt = animal.UpdatedAt
        };
    }

    private static StatusDocument ToStatusDocument(AnimalStatus status)
    {
        return status switch
        {
            ShelterStatus s => new StatusDocument { Type = "Shelter", EnteredAt = s.EnteredAt },
            AdoptedStatus s => new StatusDocument { Type = "Adopted", AdoptedAt = s.AdoptedAt, OwnerId = s.OwnerId.Value },
            ExternalOwnedStatus s => new StatusDocument { Type = "ExternalOwned", AcquiredAt = s.AcquiredAt, OwnerId = s.OwnerId.Value },
            DeceasedStatus s => new StatusDocument { Type = "Deceased", DeceasedAt = s.DeceasedAt },
            _ => throw new InvalidOperationException($"Unknown status: {status.GetType().Name}")
        };
    }
}
