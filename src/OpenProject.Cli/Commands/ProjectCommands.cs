using System.CommandLine;
using System.CommandLine.Invocation;
using Microsoft.Extensions.DependencyInjection;
using OpenProject.Cli.Core.Output;
using OpenProject.Cli.Core.Services;
using OpenProject.Cli.Infrastructure;

namespace OpenProject.Cli.Commands;

public static class ProjectCommands
{
    public static Command Create(Option<string?> urlOption, Option<string?> apiKeyOption)
    {
        var projects = new Command("projects", "Manage OpenProject projects");
        var jsonOption = new Option<bool>("--json", "Output raw JSON");

        var list = new Command("list", "List projects");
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
                    var projectService = provider.GetRequiredService<IProjectService>();
                    var items = await projectService.ListAsync(ct);
                    OutputFormatter.WriteProjects(items, asJson);
                },
                context.GetCancellationToken());
        });

        var get = new Command("get", "Get project by numeric ID or identifier");
        var idArg = new Argument<string>("id", "Project ID or identifier");
        get.AddArgument(idArg);
        get.AddOption(jsonOption);
        get.SetHandler((InvocationContext context) =>
        {
            var parseResult = context.GetParseResult();
            var id = parseResult.GetValueForArgument(idArg);
            var url = parseResult.GetValueForOption(urlOption);
            var apiKey = parseResult.GetValueForOption(apiKeyOption);
            var asJson = parseResult.GetValueForOption(jsonOption);
            var services = ServiceProviderFactory.Create(url, apiKey);

            return CommandHandler.RunAsync(
                services,
                async (provider, ct) =>
                {
                    var projectService = provider.GetRequiredService<IProjectService>();
                    var project = await projectService.GetAsync(id, ct);
                    OutputFormatter.WriteProject(project, asJson);
                },
                context.GetCancellationToken());
        });

        var create = new Command("create", "Create a new project");
        var nameOption = new Option<string>(new[] { "--name", "-n" }, "Project name") { IsRequired = true };
        var identifierOption = new Option<string>(new[] { "--identifier", "-i" }, "Project identifier") { IsRequired = true };
        var descriptionOption = new Option<string?>(new[] { "--description", "-d" }, "Project description (markdown)");
        create.AddOption(nameOption);
        create.AddOption(identifierOption);
        create.AddOption(descriptionOption);
        create.AddOption(jsonOption);
        create.SetHandler((InvocationContext context) =>
        {
            var parseResult = context.GetParseResult();
            var name = parseResult.GetValueForOption(nameOption)!;
            var identifier = parseResult.GetValueForOption(identifierOption)!;
            var description = parseResult.GetValueForOption(descriptionOption);
            var url = parseResult.GetValueForOption(urlOption);
            var apiKey = parseResult.GetValueForOption(apiKeyOption);
            var asJson = parseResult.GetValueForOption(jsonOption);
            var services = ServiceProviderFactory.Create(url, apiKey);

            return CommandHandler.RunAsync(
                services,
                async (provider, ct) =>
                {
                    var projectService = provider.GetRequiredService<IProjectService>();
                    var project = await projectService.CreateAsync(name, identifier, description, ct);
                    OutputFormatter.WriteProject(project, asJson);
                },
                context.GetCancellationToken());
        });

        projects.AddCommand(list);
        projects.AddCommand(get);
        projects.AddCommand(create);

        return projects;
    }
}
