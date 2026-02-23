using PetsRegistry.Domain.Enums;

namespace PetsRegistry.Application.Dto;

public record UpdateCatRequest(
    string Name,
    CatBreed Breed,
    DateOnly? BirthDate,
    string? Description,
    string? PhotoUrl,
    bool? Neutered,
    bool? IndoorOnly);
