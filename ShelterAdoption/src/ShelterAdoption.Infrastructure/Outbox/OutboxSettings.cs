namespace ShelterAdoption.Infrastructure.Outbox;

public class OutboxSettings
{
    public const string SectionName = "Outbox";

    public int PublisherIntervalSeconds { get; set; } = 5;
    public int ArchiveRetentionDays { get; set; } = 7;
    public int ArchiveIntervalMinutes { get; set; } = 60;
}
