using PetsRegistry.Domain.Enums;

namespace PetsRegistry.Application.Dto;

public record UpdateDogRequest(
    string Name,
    DogBreed Breed,
    DateOnly? BirthDate,
    string? Description,
    string? PhotoUrl,
    bool? Neutered,
    TrainingLevel? TrainingLevel);
