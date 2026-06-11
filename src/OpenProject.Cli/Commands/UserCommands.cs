using System.CommandLine;
using System.CommandLine.Invocation;
using Microsoft.Extensions.DependencyInjection;
using OpenProject.Cli.Core.Output;
using OpenProject.Cli.Core.Services;
using OpenProject.Cli.Infrastructure;

namespace OpenProject.Cli.Commands;

public static class UserCommands
{
    public static Command Create(Option<string?> urlOption, Option<string?> apiKeyOption)
    {
        var users = new Command("users", "Manage OpenProject users");
        var jsonOption = new Option<bool>("--json", "Output raw JSON");

        var me = new Command("me", "Show the current authenticated user");
        me.AddOption(jsonOption);
        me.SetHandler((InvocationContext context) =>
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
                    var userService = provider.GetRequiredService<IUserService>();
                    var user = await userService.GetCurrentAsync(ct);
                    OutputFormatter.WriteUser(user, asJson);
                },
                context.GetCancellationToken());
        });

        var list = new Command("list", "List users");
        list.AddOption(jsonOption);
        list.SetHandler((InvocationContext context) =>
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
                    var userService = provider.GetRequiredService<IUserService>();
                    var items = await userService.ListAsync(ct);
                    OutputFormatter.WriteUsers(items, asJson);
                },
                context.GetCancellationToken());
        });

        users.AddCommand(me);
        users.AddCommand(list);

        return users;
    }
}
