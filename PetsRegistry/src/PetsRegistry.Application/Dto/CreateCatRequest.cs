using PetsRegistry.Domain.Enums;

namespace PetsRegistry.Application.Dto;

public record CreateCatRequest(
    string Name,
    CatBreed Breed,
    DateOnly? BirthDate,
    MicrochipRequest? Microchip,
    string? Description,
    string? PhotoUrl,
    bool? Neutered,
    bool? IndoorOnly);
