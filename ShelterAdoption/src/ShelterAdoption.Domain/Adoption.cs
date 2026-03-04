namespace ShelterAdoption.Domain;

public enum AdoptionStatus
{
    Pending,
    Completed,
    Reverted
}

public class Adoption
{
    public Guid Id { get; private set; }
    public Guid AnimalId { get; private set; }
    public Guid PersonId { get; private set; }
    public AdoptionStatus Status { get; private set; } = AdoptionStatus.Pending;
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? RevertedAt { get; private set; }

    public Adoption(Guid id, Guid animalId, Guid personId, DateTime createdAt)
    {
        Id = id;
        AnimalId = animalId;
        PersonId = personId;
        CreatedAt = createdAt;
    }

    private Adoption(Guid id, Guid animalId, Guid personId, DateTime createdAt, AdoptionStatus status, DateTime? completedAt, DateTime? revertedAt)
        : this(id, animalId, personId, createdAt)
    {
        Status = status;
        CompletedAt = completedAt;
        RevertedAt = revertedAt;
    }

    /// <summary>Restore from persistence.</summary>
    public static Adoption FromPersistence(Guid id, Guid animalId, Guid personId, DateTime createdAt, AdoptionStatus status, DateTime? completedAt, DateTime? revertedAt) =>
        new(id, animalId, personId, createdAt, status, completedAt, revertedAt);

    public void MarkCompleted(DateTime at)
    {
        Status = AdoptionStatus.Completed;
        CompletedAt = at;
    }

    public void MarkReverted(DateTime at)
    {
        Status = AdoptionStatus.Reverted;
        RevertedAt = at;
    }
}
