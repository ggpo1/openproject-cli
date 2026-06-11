using System.CommandLine;
using System.CommandLine.Invocation;
using Microsoft.Extensions.DependencyInjection;
using OpenProject.Cli.Core.Output;
using OpenProject.Cli.Core.Services;
using OpenProject.Cli.Infrastructure;

namespace OpenProject.Cli.Commands;

public static class WorkPackageCommands
{
    public static Command Create(Option<string?> urlOption, Option<string?> apiKeyOption)
    {
        var workPackages = new Command("work-packages", "Manage work packages (tasks)");
        var jsonOption = new Option<bool>("--json", "Output raw JSON");
        var projectOption = new Option<string?>(new[] { "--project", "-p" }, "Project ID or identifier");

        var list = new Command("list", "List work packages");
        var filterOption = new Option<string?>(
            new[] { "--filter", "-f" },
            "OpenProject filters JSON, e.g. [{\"status\":{\"operator\":\"o\",\"values\":[\"1\"]}}]");
        var pageSizeOption = new Option<int?>("--page-size", "Page size");
        list.AddOption(projectOption);
        list.AddOption(filterOption);
        list.AddOption(pageSizeOption);
        list.AddOption(jsonOption);
        list.SetHandler((InvocationContext context) =>
        {
            var parseResult = context.GetParseResult();
            var project = parseResult.GetValueForOption(projectOption);
            var filter = parseResult.GetValueForOption(filterOption);
            var pageSize = parseResult.GetValueForOption(pageSizeOption);
            var url = parseResult.GetValueForOption(urlOption);
            var apiKey = parseResult.GetValueForOption(apiKeyOption);
            var asJson = parseResult.GetValueForOption(jsonOption);
            var services = ServiceProviderFactory.Create(url, apiKey);

            return CommandHandler.RunAsync(
                services,
                async (provider, ct) =>
                {
                    var service = provider.GetRequiredService<IWorkPackageService>();
                    var items = await service.ListAsync(project, filter, pageSize, ct);
                    OutputFormatter.WriteWorkPackages(items, asJson);
                },
                context.GetCancellationToken());
        });

        var get = new Command("get", "Get work package by ID");
        var idArg = new Argument<int>("id", "Work package ID");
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
                    var service = provider.GetRequiredService<IWorkPackageService>();
                    var workPackage = await service.GetAsync(id, ct);
                    OutputFormatter.WriteWorkPackage(workPackage, asJson);
                },
                context.GetCancellationToken());
        });

        var create = new Command("create", "Create a work package in a project");
        var subjectOption = new Option<string>(new[] { "--subject", "-s" }, "Subject") { IsRequired = true };
        var descriptionOption = new Option<string?>(new[] { "--description", "-d" }, "Description (markdown)");
        var typeOption = new Option<int?>("--type-id", "Work package type ID");
        var statusOption = new Option<int?>("--status-id", "Status ID");
        var assigneeOption = new Option<int?>("--assignee-id", "Assignee user ID");
        create.AddOption(projectOption);
        create.AddOption(subjectOption);
        create.AddOption(descriptionOption);
        create.AddOption(typeOption);
        create.AddOption(statusOption);
        create.AddOption(assigneeOption);
        create.AddOption(jsonOption);
        create.SetHandler((InvocationContext context) =>
        {
            var parseResult = context.GetParseResult();
            var project = parseResult.GetValueForOption(projectOption);
            if (string.IsNullOrWhiteSpace(project))
            {
                Console.Error.WriteLine("Project is required. Use --project.");
                Environment.ExitCode = 1;
                return Task.CompletedTask;
            }

            var subject = parseResult.GetValueForOption(subjectOption)!;
            var description = parseResult.GetValueForOption(descriptionOption);
            var typeId = parseResult.GetValueForOption(typeOption);
            var statusId = parseResult.GetValueForOption(statusOption);
            var assigneeId = parseResult.GetValueForOption(assigneeOption);
            var url = parseResult.GetValueForOption(urlOption);
            var apiKey = parseResult.GetValueForOption(apiKeyOption);
            var asJson = parseResult.GetValueForOption(jsonOption);
            var services = ServiceProviderFactory.Create(url, apiKey);

            return CommandHandler.RunAsync(
                services,
                async (provider, ct) =>
                {
                    var service = provider.GetRequiredService<IWorkPackageService>();
                    var workPackage = await service.CreateAsync(
                        project,
                        subject,
                        description,
                        typeId,
                        statusId,
                        assigneeId,
                        ct);
                    OutputFormatter.WriteWorkPackage(workPackage, asJson);
                },
                context.GetCancellationToken());
        });

        var update = new Command("update", "Update a work package");
        var updateIdArg = new Argument<int>("id", "Work package ID");
        var updateSubjectOption = new Option<string?>(new[] { "--subject", "-s" }, "New subject");
        var updateDescriptionOption = new Option<string?>(new[] { "--description", "-d" }, "New description");
        var updateStatusOption = new Option<int?>("--status-id", "New status ID");
        var updateAssigneeOption = new Option<int?>("--assignee-id", "New assignee user ID");
        var progressOption = new Option<int?>("--progress", "Completion percentage (0-100)");
        update.AddArgument(updateIdArg);
        update.AddOption(updateSubjectOption);
        update.AddOption(updateDescriptionOption);
        update.AddOption(updateStatusOption);
        update.AddOption(updateAssigneeOption);
        update.AddOption(progressOption);
        update.AddOption(jsonOption);
        update.SetHandler((InvocationContext context) =>
        {
            var parseResult = context.GetParseResult();
            var id = parseResult.GetValueForArgument(updateIdArg);
            var subject = parseResult.GetValueForOption(updateSubjectOption);
            var description = parseResult.GetValueForOption(updateDescriptionOption);
            var statusId = parseResult.GetValueForOption(updateStatusOption);
            var assigneeId = parseResult.GetValueForOption(updateAssigneeOption);
            var progress = parseResult.GetValueForOption(progressOption);
            var url = parseResult.GetValueForOption(urlOption);
            var apiKey = parseResult.GetValueForOption(apiKeyOption);
            var asJson = parseResult.GetValueForOption(jsonOption);
            var services = ServiceProviderFactory.Create(url, apiKey);

            return CommandHandler.RunAsync(
                services,
                async (provider, ct) =>
                {
                    var service = provider.GetRequiredService<IWorkPackageService>();
                    var workPackage = await service.UpdateAsync(
                        id,
                        subject,
                        description,
                        statusId,
                        assigneeId,
                        progress,
                        ct);
                    OutputFormatter.WriteWorkPackage(workPackage, asJson);
                },
                context.GetCancellationToken());
        });

        workPackages.AddCommand(list);
        workPackages.AddCommand(get);
        workPackages.AddCommand(create);
        workPackages.AddCommand(update);

        return workPackages;
    }
}
