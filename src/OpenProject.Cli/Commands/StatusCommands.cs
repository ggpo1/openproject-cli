using System.CommandLine;
using System.CommandLine.Invocation;
using Microsoft.Extensions.DependencyInjection;
using OpenProject.Cli.Core.Output;
using OpenProject.Cli.Core.Services;
using OpenProject.Cli.Infrastructure;

namespace OpenProject.Cli.Commands;

public static class StatusCommands
{
    public static Command Create(Option<string?> urlOption, Option<string?> apiKeyOption)
    {
        var statuses = new Command("statuses", "List available work package statuses");
        var jsonOption = new Option<bool>("--json", "Output raw JSON");

        statuses.AddOption(jsonOption);
        statuses.SetHandler((InvocationContext context) =>
        {
            var parseResult = context.GetParseResult();
            var url = parseResult.GetValueForOption(urlOption);
            var apiKey = parseResult.GetValueForOption(apiKeyOption);
            var asJson = parseResult.GetValueForOption(jsonOption);
            var services = ServiceProviderFactory.Create(url, apiKey);

            return CommandHandler.RunAsync(
                services,
                async (provider, ct) =>
                {
                    var statusService = provider.GetRequiredService<IStatusService>();
                    var items = await statusService.ListAsync(ct);
                    OutputFormatter.WriteStatuses(items, asJson);
                },
                context.GetCancellationToken());
        });

        return statuses;
    }
}
