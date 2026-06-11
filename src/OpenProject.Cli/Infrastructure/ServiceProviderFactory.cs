using Microsoft.Extensions.DependencyInjection;
using OpenProject.Cli.Core.Extensions;

namespace OpenProject.Cli.Infrastructure;

public static class ServiceProviderFactory
{
    public static IServiceProvider Create(string? baseUrlOverride = null, string? apiKeyOverride = null)
    {
        var configuration = CliConfiguration.Build(baseUrlOverride, apiKeyOverride);
        return new ServiceCollection()
            .AddOpenProjectCliCore(configuration)
            .BuildServiceProvider();
    }
}
