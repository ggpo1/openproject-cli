using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenProject.Cli.Core.Api;
using OpenProject.Cli.Core.Configuration;
using OpenProject.Cli.Core.Services;

namespace OpenProject.Cli.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOpenProjectCliCore(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<OpenProjectOptions>(configuration.GetSection(OpenProjectOptions.SectionName));

        services.AddHttpClient<IOpenProjectClient, OpenProjectClient>((serviceProvider, client) =>
        {
            var options = configuration.GetSection(OpenProjectOptions.SectionName).Get<OpenProjectOptions>()
                ?? new OpenProjectOptions();
            client.BaseAddress = options.GetBaseUri();
            client.Timeout = TimeSpan.FromSeconds(60);
        });

        services.AddSingleton<ConfigFileStore>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IWorkPackageService, WorkPackageService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IStatusService, StatusService>();

        return services;
    }
}
