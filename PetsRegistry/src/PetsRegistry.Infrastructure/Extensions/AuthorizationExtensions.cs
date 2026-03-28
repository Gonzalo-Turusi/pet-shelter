using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using PetsRegistry.Infrastructure.Authorization.Handlers;
using PetsRegistry.Infrastructure.Authorization.Policies;

namespace PetsRegistry.Infrastructure.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddKeycloakAuthorization(this IServiceCollection services)
    {
        // Register the custom authorization handler
        services.AddSingleton<IAuthorizationHandler, RealmAccessHandler>();

        // Add authorization policies using the scalable policy builder
        services.AddAuthorizationBuilder()
            .AddRealmAccessPolicies()
            .AddCustomPolicies();

        return services;
    }
}
