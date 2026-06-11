using Microsoft.Extensions.Configuration;
using OpenProject.Cli.Core.Configuration;

namespace OpenProject.Cli.Infrastructure;

public static class CliConfiguration
{
    public static IConfiguration Build(string? baseUrlOverride = null, string? apiKeyOverride = null)
    {
        var configStore = new ConfigFileStore();
        var fileOptions = configStore.Load();
        var envUrl = Environment.GetEnvironmentVariable("OPENPROJECT_URL");
        var envApiKey = Environment.GetEnvironmentVariable("OPENPROJECT_API_KEY");

        var builder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{OpenProjectOptions.SectionName}:BaseUrl"] =
                    baseUrlOverride ?? envUrl ?? fileOptions.BaseUrl ?? OpenProjectOptions.DefaultBaseUrl,
                [$"{OpenProjectOptions.SectionName}:ApiKey"] =
                    apiKeyOverride ?? envApiKey ?? fileOptions.ApiKey,
            })
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
