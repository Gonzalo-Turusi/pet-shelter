using PetsRegistry.Domain.Enums;
using PetsRegistry.Domain.Status;
using PetsRegistry.Domain.ValueObjects;

namespace PetsRegistry.Domain.Entities;

public class Dog : Animal
{
    public DogBreed Breed { get; protected set; }
    public bool? Neutered { get; protected set; }
    public TrainingLevel? TrainingLevel { get; protected set; }

    private Dog() { }

    public Dog(
        AnimalId id,
        string name,
        DogBreed breed,
        DateOnly? birthDate,
        AnimalStatus status,
        MicrochipInfo? microchip,
        PersonId? currentOwnerId,
        string? description,
        string? photoUrl,
        bool? neutered = null,
        TrainingLevel? trainingLevel = null,
        IReadOnlyList<Sponsorship>? sponsors = null)
        : base(id, name, birthDate, status, microchip, currentOwnerId, description, photoUrl, sponsors)
    {
        Breed = breed;
        Neutered = neutered;
        TrainingLevel = trainingLevel;
    }

    public void UpdateDogInfo(string name, DogBreed breed, DateOnly? birthDate, string? description, string? photoUrl, bool? neutered, TrainingLevel? trainingLevel)
    {
        base.UpdateInfo(name, birthDate, description, photoUrl);
        Breed = breed;
        Neutered = neutered;
        TrainingLevel = trainingLevel;
    }
}
