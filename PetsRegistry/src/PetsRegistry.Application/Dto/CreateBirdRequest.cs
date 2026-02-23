using PetsRegistry.Domain.Enums;

namespace PetsRegistry.Application.Dto;

public record CreateBirdRequest(
    string Name,
    BirdBreed Breed,
    DateOnly? BirthDate,
    MicrochipRequest? Microchip,
    string? Description,
    string? PhotoUrl,
    string? CageRequirements);
