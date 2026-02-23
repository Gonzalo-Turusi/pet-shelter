using PetsRegistry.Domain.Enums;
using PetsRegistry.Domain.Status;
using PetsRegistry.Domain.ValueObjects;

namespace PetsRegistry.Domain.Entities;

public class Bird : Animal
{
    public BirdBreed Breed { get; protected set; }
    public string? CageRequirements { get; protected set; }

    private Bird() { }

    public Bird(
        AnimalId id,
        string name,
        BirdBreed breed,
        DateOnly? birthDate,
        AnimalStatus status,
        MicrochipInfo? microchip,
        PersonId? currentOwnerId,
        string? description,
        string? photoUrl,
        string? cageRequirements = null,
        IReadOnlyList<Sponsorship>? sponsors = null)
        : base(id, name, birthDate, status, microchip, currentOwnerId, description, photoUrl, sponsors)
    {
        Breed = breed;
        CageRequirements = cageRequirements;
    }

    public void UpdateBirdInfo(string name, BirdBreed breed, DateOnly? birthDate, string? description, string? photoUrl, string? cageRequirements)
    {
        base.UpdateInfo(name, birthDate, description, photoUrl);
        Breed = breed;
        CageRequirements = cageRequirements;
    }
}
