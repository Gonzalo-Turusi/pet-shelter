namespace ShelterAdoption.Domain;

/// <summary>
/// Business rules for adoption eligibility.
/// </summary>
public static class AdoptionEligibility
{
    /// <summary>Minimum age in months to be adoptable (very young puppies are not adopted).</summary>
    public const int MinimumAgeMonthsForAdoption = 3;

    /// <summary>
    /// Indicates whether an animal can be adopted based on its birth date.
    /// Animals younger than 3 months cannot be adopted.
    /// If birth date is unknown, the animal is considered eligible (not blocked).
    /// </summary>
    /// <param name="birthDate">Animal's birth date; null if unknown.</param>
    /// <param name="asOf">Reference date (typically UtcNow) to calculate age.</param>
    public static bool CanBeAdopted(DateTime? birthDate, DateTime asOf)
    {
        if (birthDate == null)
            return true;

        var ageInMonths = (asOf.Year - birthDate.Value.Year) * 12 + (asOf.Month - birthDate.Value.Month);
        if (asOf.Day < birthDate.Value.Day)
            ageInMonths--;

        return ageInMonths >= MinimumAgeMonthsForAdoption;
    }
}
