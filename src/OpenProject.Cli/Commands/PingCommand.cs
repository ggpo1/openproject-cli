using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using OpenProject.Cli.Core.Services;
using OpenProject.Cli.Infrastructure;

namespace OpenProject.Cli.Commands;

public static class PingCommand
{
    public static Command Create(Option<string?> urlOption, Option<string?> apiKeyOption)
    {
        var command = new Command("ping", "Check connectivity and authentication");

        command.SetApiHandler(urlOption, apiKeyOption, async (url, apiKey, cancellationToken) =>
        {
            var services = ServiceProviderFactory.Create(url, apiKey);
            await CommandHandler.RunAsync(
                services,
                async (provider, ct) =>
                {
                    var userService = provider.GetRequiredService<IUserService>();
                    var user = await userService.GetCurrentAsync(ct);
                    Console.WriteLine($"Connected as {user.DisplayName} ({user.Login})");
                },
                cancellationToken);
        });

        return command;
    }
}
