using PetsRegistry.Domain.Enums;

namespace PetsRegistry.Application.Dto;

public record CreateDogRequest(
    string Name,
    DogBreed Breed,
    DateOnly? BirthDate,
    MicrochipRequest? Microchip,
    string? Description,
    string? PhotoUrl,
    bool? Neutered,
    TrainingLevel? TrainingLevel);
