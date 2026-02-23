namespace PetsRegistry.Domain.ValueObjects;

public sealed record MicrochipInfo(string Brand, string Id, DateTime InstalledAt)
{
    public static MicrochipInfo Create(string brand, string id, DateTime installedAt)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Microchip brand cannot be empty", nameof(brand));
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Microchip id cannot be empty", nameof(id));
        return new MicrochipInfo(brand, id, installedAt);
    }
}
