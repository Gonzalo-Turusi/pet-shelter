using Microsoft.AspNetCore.Authorization;
using PetsRegistry.Infrastructure.Authorization.Policies;

namespace PetsRegistry.Infrastructure.Authorization.Policies;

public static class PolicyBuilder
{
    public static AuthorizationBuilder AddRealmAccessPolicies(this AuthorizationBuilder builder)
    {
        foreach (var policy in AuthorizationPolicies.RealmAccessPolicies)
        {
            builder.AddPolicy(policy.Key, policyBuilder =>
                policyBuilder.AddRequirements(policy.Value));
        }

        return builder;
    }

    public static AuthorizationBuilder AddCustomPolicies(this AuthorizationBuilder builder)
    {
        // Add any custom policies here
        // Example: builder.AddPolicy("CustomPolicy", policy => policy.RequireRole("CustomRole"));
        
        return builder;
    }
}
