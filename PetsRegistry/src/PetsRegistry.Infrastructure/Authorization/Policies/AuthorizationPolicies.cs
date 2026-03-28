using PetsRegistry.Infrastructure.Authorization.Requirements;

namespace PetsRegistry.Infrastructure.Authorization.Policies;

public static class AuthorizationPolicies
{
    public static readonly Dictionary<string, RealmAccessRequirement> RealmAccessPolicies = new()
    {
        ["ShelterStaff"] = new RealmAccessRequirement("shelter-staff"),
        ["Admin"] = new RealmAccessRequirement("admin"),
        ["Veterinarian"] = new RealmAccessRequirement("veterinarian"),
        ["Adopter"] = new RealmAccessRequirement("adopter")
    };

    // Convenience properties for common policies
    public const string ShelterStaff = "ShelterStaff";
    public const string Admin = "Admin";
    public const string Veterinarian = "Veterinarian";
    public const string Adopter = "Adopter";

    public static IEnumerable<string> AllPolicyNames => RealmAccessPolicies.Keys;
    
    public static RealmAccessRequirement? GetRequirement(string policyName)
    {
        return RealmAccessPolicies.TryGetValue(policyName, out var requirement) ? requirement : null;
    }
}
