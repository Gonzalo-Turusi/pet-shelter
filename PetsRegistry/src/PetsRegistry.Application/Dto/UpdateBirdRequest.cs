using PetsRegistry.Domain.Enums;

namespace PetsRegistry.Application.Dto;

public record UpdateBirdRequest(
    string Name,
    BirdBreed Breed,
    DateOnly? BirthDate,
    string? Description,
    string? PhotoUrl,
    string? CageRequirements);
