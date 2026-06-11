using System.Text.Json;
using OpenProject.Cli.Core.Api;
using OpenProject.Cli.Core.Models;
using OpenProject.Cli.Core.Models.Hal;

namespace OpenProject.Cli.Core.Services;

public sealed class WorkPackageService(
    IOpenProjectClient client,
    IProjectService projectService) : IWorkPackageService
{
    public async Task<IReadOnlyList<WorkPackage>> ListAsync(
        string? project = null,
        string? filter = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var path = string.IsNullOrWhiteSpace(project)
            ? "/api/v3/work_packages"
            : $"/api/v3/projects/{project}/work_packages";

        var query = new List<string>();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            query.Add($"filters={Uri.EscapeDataString(filter)}");
        }

        if (pageSize is > 0)
        {
            query.Add($"pageSize={pageSize.Value}");
        }

        if (query.Count > 0)
        {
            path = $"{path}?{string.Join('&', query)}";
        }

        var collection = await client.GetAsync<HalCollection<WorkPackage>>(path, cancellationToken);
        return collection.Embedded?.Elements ?? [];
    }

    public async Task<WorkPackage> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        return await client.GetAsync<WorkPackage>($"/api/v3/work_packages/{id}", cancellationToken);
    }

    public async Task<WorkPackage> CreateAsync(
        string project,
        string subject,
        string? description = null,
        int? typeId = null,
        int? statusId = null,
        int? assigneeId = null,
        CancellationToken cancellationToken = default)
    {
        var projectResource = await projectService.GetAsync(project, cancellationToken);
        var payload = BuildWorkPackagePayload(subject, description, typeId, statusId, assigneeId);

        return await client.PostAsync<Dictionary<string, object?>, WorkPackage>(
            $"/api/v3/projects/{projectResource.Id}/work_packages",
            payload,
            cancellationToken);
    }

    public async Task<WorkPackage> UpdateAsync(
        int id,
        string? subject = null,
        string? description = null,
        int? statusId = null,
        int? assigneeId = null,
        int? percentageDone = null,
        CancellationToken cancellationToken = default)
    {
        var current = await GetAsync(id, cancellationToken);
        var payload = new Dictionary<string, object?>();

        if (!string.IsNullOrWhiteSpace(subject))
        {
            payload["subject"] = subject;
        }

        if (description is not null)
        {
            payload["description"] = new Dictionary<string, string?>
            {
                ["format"] = "markdown",
                ["raw"] = description,
            };
        }

        if (percentageDone is not null)
        {
            payload["percentageDone"] = percentageDone.Value;
        }

        if (current.LockVersion is not null)
        {
            payload["lockVersion"] = current.LockVersion.Value;
        }

        var links = new Dictionary<string, object?>();

        if (statusId is not null)
        {
            links["status"] = new Dictionary<string, string>
            {
                ["href"] = $"/api/v3/statuses/{statusId.Value}",
            };
        }

        if (assigneeId is not null)
        {
            links["assignee"] = new Dictionary<string, string>
            {
                ["href"] = $"/api/v3/users/{assigneeId.Value}",
            };
        }

        if (links.Count > 0)
        {
            payload["_links"] = links;
        }

        return await client.PatchAsync<Dictionary<string, object?>, WorkPackage>(
            $"/api/v3/work_packages/{id}",
            payload,
            cancellationToken);
    }

    private static Dictionary<string, object?> BuildWorkPackagePayload(
        string subject,
        string? description,
        int? typeId,
        int? statusId,
        int? assigneeId)
    {
        var payload = new Dictionary<string, object?>
        {
            ["subject"] = subject,
        };

        if (!string.IsNullOrWhiteSpace(description))
        {
            payload["description"] = new Dictionary<string, string?>
            {
                ["format"] = "markdown",
                ["raw"] = description,
            };
        }

        var links = new Dictionary<string, object?>();

        if (typeId is not null)
        {
            links["type"] = new Dictionary<string, string>
            {
                ["href"] = $"/api/v3/types/{typeId.Value}",
            };
        }

        if (statusId is not null)
        {
            links["status"] = new Dictionary<string, string>
            {
                ["href"] = $"/api/v3/statuses/{statusId.Value}",
            };
        }

        if (assigneeId is not null)
        {
            links["assignee"] = new Dictionary<string, string>
            {
                ["href"] = $"/api/v3/users/{assigneeId.Value}",
            };
        }

        if (links.Count > 0)
        {
            payload["_links"] = links;
        }

        return payload;
    }
}
