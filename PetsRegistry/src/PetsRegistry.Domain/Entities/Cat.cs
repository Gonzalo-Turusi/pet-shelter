using PetsRegistry.Domain.Enums;
using PetsRegistry.Domain.Status;
using PetsRegistry.Domain.ValueObjects;

namespace PetsRegistry.Domain.Entities;

public class Cat : Animal
{
    public CatBreed Breed { get; protected set; }
    public bool? Neutered { get; protected set; }
    public bool? IndoorOnly { get; protected set; }

    private Cat() { }

    public Cat(
        AnimalId id,
        string name,
        CatBreed breed,
        DateOnly? birthDate,
        AnimalStatus status,
        MicrochipInfo? microchip,
        PersonId? currentOwnerId,
        string? description,
        string? photoUrl,
        bool? neutered = null,
        bool? indoorOnly = null,
        IReadOnlyList<Sponsorship>? sponsors = null)
        : base(id, name, birthDate, status, microchip, currentOwnerId, description, photoUrl, sponsors)
    {
        Breed = breed;
        Neutered = neutered;
        IndoorOnly = indoorOnly;
    }

    public void UpdateCatInfo(string name, CatBreed breed, DateOnly? birthDate, string? description, string? photoUrl, bool? neutered, bool? indoorOnly)
    {
        base.UpdateInfo(name, birthDate, description, photoUrl);
        Breed = breed;
        Neutered = neutered;
        IndoorOnly = indoorOnly;
    }
}
