using PetsRegistry.Domain.Status;
using PetsRegistry.Domain.ValueObjects;

namespace PetsRegistry.Domain.Entities;

public abstract class Animal
{
    private readonly List<Sponsorship> _sponsors = new();

    public AnimalId Id { get; protected set; }
    public string Name { get; protected set; } = string.Empty;
    public DateOnly? BirthDate { get; protected set; }
    public AnimalStatus Status { get; protected set; } = null!;
    public MicrochipInfo? Microchip { get; protected set; }
    public PersonId? CurrentOwnerId { get; protected set; }
    public string? Description { get; protected set; }
    public string? PhotoUrl { get; protected set; }
    /// <summary>Sponsors only apply when status is Shelter; cleared when status changes away from Shelter.</summary>
    public IReadOnlyList<Sponsorship> Sponsors => _sponsors;
    public DateTime RegisteredAt { get; protected set; }
    public DateTime UpdatedAt { get; protected set; }

    /// <summary>
    /// Age in years, computed from BirthDate. Returns null if BirthDate is not set.
    /// Calculation: (Today - BirthDate) in days / 365.25 for approximate years.
    /// </summary>
    public int? Age
    {
        get
        {
            if (!BirthDate.HasValue) return null;
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var days = (today.ToDateTime(TimeOnly.MinValue) - BirthDate.Value.ToDateTime(TimeOnly.MinValue)).TotalDays;
            return (int)(days / 365.25);
        }
    }

    protected Animal() { }

    protected Animal(
        AnimalId id,
        string name,
        DateOnly? birthDate,
        AnimalStatus status,
        MicrochipInfo? microchip,
        PersonId? currentOwnerId,
        string? description,
        string? photoUrl,
        IReadOnlyList<Sponsorship>? sponsors = null)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        BirthDate = birthDate;
        Status = status ?? throw new ArgumentNullException(nameof(status));
        Microchip = microchip;
        CurrentOwnerId = currentOwnerId;
        Description = description;
        PhotoUrl = photoUrl;
        if (sponsors != null)
            _sponsors.AddRange(sponsors);
        var now = DateTime.UtcNow;
        RegisteredAt = now;
        UpdatedAt = now;
    }

    public void UpdateInfo(string name, DateOnly? birthDate, string? description, string? photoUrl)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        BirthDate = birthDate;
        Description = description;
        PhotoUrl = photoUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeStatus(AnimalStatus newStatus)
    {
        var wasShelter = Status is ShelterStatus;
        if (wasShelter && newStatus is not ShelterStatus)
        {
            var endedAt = DateTime.UtcNow;
            for (var i = 0; i < _sponsors.Count; i++)
            {
                if (_sponsors[i].EndedAt == null)
                    _sponsors[i] = _sponsors[i] with { EndedAt = endedAt };
            }
        }

        Status = newStatus ?? throw new ArgumentNullException(nameof(newStatus));
        if (newStatus is AdoptedStatus adopted)
            CurrentOwnerId = adopted.OwnerId;
        else if (newStatus is ExternalOwnedStatus external)
            CurrentOwnerId = external.OwnerId;
        else
            CurrentOwnerId = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Adds a sponsor. Only allowed when animal status is Shelter.</summary>
    public void AddSponsor(PersonId sponsorId, DateTime startedAt)
    {
        if (Status is not ShelterStatus)
            throw new InvalidOperationException("Can only add sponsors when animal status is Shelter.");
        _sponsors.Add(new Sponsorship(sponsorId, startedAt, EndedAt: null));
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Marks the sponsorship for the given person as ended. Only allowed when animal status is Shelter.</summary>
    public void EndSponsorship(PersonId sponsorId, DateTime endedAt)
    {
        if (Status is not ShelterStatus)
            throw new InvalidOperationException("Can only end sponsorship when animal status is Shelter.");
        var idx = _sponsors.FindIndex(s => s.SponsorId.Value == sponsorId.Value && s.EndedAt == null);
        if (idx < 0) return;
        var s = _sponsors[idx];
        _sponsors[idx] = s with { EndedAt = endedAt };
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetMicrochip(MicrochipInfo microchip)
    {
        Microchip = microchip ?? throw new ArgumentNullException(nameof(microchip));
        UpdatedAt = DateTime.UtcNow;
    }
}
