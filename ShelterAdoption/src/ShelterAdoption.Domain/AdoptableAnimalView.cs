namespace ShelterAdoption.Domain;

/// <summary>
/// Read model: animal in shelter, built from AnimalRegistered / AnimalStatusChanged events.
/// </summary>
public class AdoptableAnimalView
{
    public Guid AnimalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? Description { get; set; }
    public string? PhotoUrl { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsAvailable { get; set; } = true; // false when status is not Shelter
}
