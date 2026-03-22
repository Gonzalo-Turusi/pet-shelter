using Microsoft.Extensions.Configuration;
using OLT.Extensions.Configuration.Infisical;

namespace Identity.Api.Configuration;

public static class InfisicalConfiguration
{
    /// <summary>
    /// Adds Infisical as a configuration source if the necessary environment variables are set.
    /// <param name="configuration">The configuration builder to add Infisical to.</param>
    /// <param name="existingConfig">The existing configuration to check for Infisical environment variables.</param>
    /// <param name="reloadInterval">The interval at which to reload the configuration from Infisical.</param>
    /// <returns>The configuration builder with Infisical added as a source.</returns>
    /// </summary>
    public static IConfigurationBuilder AddInfisicalIfConfigured(
        this IConfigurationBuilder configuration,
        IConfiguration existingConfig,
        TimeSpan? reloadInterval = null)
    {
        var projectId = existingConfig["INFISICAL_PROJECT_ID"];
        var environment = existingConfig["INFISICAL_ENVIRONMENT"];
        var clientId = existingConfig["INFISICAL_CLIENT_ID"];
        var clientSecret = existingConfig["INFISICAL_CLIENT_SECRET"];

        if (string.IsNullOrWhiteSpace(projectId) || string.IsNullOrWhiteSpace(environment)
            || string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            return configuration;

        var options = new InfisicalOptions
        {
            ClientId = clientId,
            ClientSecret = clientSecret,
            ProjectId = projectId,
            Environment = environment,
            Path = existingConfig["INFISICAL_SECRET_PATH"] ?? "/",
            Recursive = true
        };

        return configuration.AddInfisical(options, false, reloadInterval ?? TimeSpan.FromMinutes(10));
    }
}
