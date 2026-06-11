using System.Text.Json;
using OpenProject.Cli.Core.Api;
using OpenProject.Cli.Core.Models;
using OpenProject.Cli.Core.Models.Hal;

namespace OpenProject.Cli.Core.Output;

public static class OutputFormatter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static void WriteError(Exception exception)
    {
        if (exception is OpenProjectApiException apiException)
        {
            Console.Error.WriteLine($"API error ({(int)apiException.StatusCode}): {apiException.Message}");
            return;
        }

        Console.Error.WriteLine(exception.Message);
    }

    public static void WriteJson<T>(T value) =>
        Console.WriteLine(JsonSerializer.Serialize(value, JsonOptions));

    public static void WriteProjects(IEnumerable<Project> projects, bool asJson)
    {
        if (asJson)
        {
            WriteJson(projects);
            return;
        }

        foreach (var project in projects)
        {
            var status = project.Active ? "active" : "archived";
            Console.WriteLine($"{project.Id,6}  {project.Identifier,-20}  {project.Name} ({status})");
        }
    }

    public static void WriteProject(Project project, bool asJson)
    {
        if (asJson)
        {
            WriteJson(project);
            return;
        }

        Console.WriteLine($"ID:          {project.Id}");
        Console.WriteLine($"Identifier:  {project.Identifier}");
        Console.WriteLine($"Name:        {project.Name}");
        Console.WriteLine($"Active:      {project.Active}");
        Console.WriteLine($"Public:      {project.Public}");

        if (!string.IsNullOrWhiteSpace(project.Description?.Raw))
        {
            Console.WriteLine($"Description: {project.Description.Raw}");
        }
    }

    public static void WriteWorkPackages(IEnumerable<WorkPackage> workPackages, bool asJson)
    {
        if (asJson)
        {
            WriteJson(workPackages);
            return;
        }

        foreach (var workPackage in workPackages)
        {
            var status = GetLinkTitle(workPackage.Links, "status") ?? "-";
            var type = GetLinkTitle(workPackage.Links, "type") ?? "-";
            var assignee = GetLinkTitle(workPackage.Links, "assignee") ?? "-";
            Console.WriteLine(
                $"{workPackage.Id,6}  {workPackage.Subject,-40}  [{status}]  {type}  -> {assignee}");
        }
    }

    public static void WriteWorkPackage(WorkPackage workPackage, bool asJson)
    {
        if (asJson)
        {
            WriteJson(workPackage);
            return;
        }

        Console.WriteLine($"ID:          {workPackage.Id}");
        Console.WriteLine($"Subject:     {workPackage.Subject}");
        Console.WriteLine($"Status:      {GetLinkTitle(workPackage.Links, "status") ?? "-"}");
        Console.WriteLine($"Type:        {GetLinkTitle(workPackage.Links, "type") ?? "-"}");
        Console.WriteLine($"Assignee:    {GetLinkTitle(workPackage.Links, "assignee") ?? "-"}");
        Console.WriteLine($"Progress:    {workPackage.PercentageDone ?? 0}%");

        if (!string.IsNullOrWhiteSpace(workPackage.Description?.Raw))
        {
            Console.WriteLine($"Description: {workPackage.Description.Raw}");
        }
    }

    public static void WriteUsers(IEnumerable<User> users, bool asJson)
    {
        if (asJson)
        {
            WriteJson(users);
            return;
        }

        foreach (var user in users)
        {
            Console.WriteLine($"{user.Id,6}  {user.Login,-20}  {user.DisplayName}  {user.Email}");
        }
    }

    public static void WriteUser(User user, bool asJson)
    {
        if (asJson)
        {
            WriteJson(user);
            return;
        }

        Console.WriteLine($"ID:         {user.Id}");
        Console.WriteLine($"Login:      {user.Login}");
        Console.WriteLine($"Name:       {user.DisplayName}");
        Console.WriteLine($"Email:      {user.Email}");
        Console.WriteLine($"Admin:      {user.Admin}");
        Console.WriteLine($"Status:     {user.Status}");
    }

    public static void WriteStatuses(IEnumerable<Status> statuses, bool asJson)
    {
        if (asJson)
        {
            WriteJson(statuses);
            return;
        }

        foreach (var status in statuses)
        {
            var closed = status.IsClosed ? "closed" : "open";
            Console.WriteLine($"{status.Id,4}  {status.Name} ({closed})");
        }
    }

    private static string? GetLinkTitle(Dictionary<string, HalLink>? links, string key) =>
        links is not null && links.TryGetValue(key, out var link) ? link.Title : null;
}
