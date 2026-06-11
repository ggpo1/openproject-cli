using OpenProject.Cli.Core.Api;
using OpenProject.Cli.Core.Models;
using OpenProject.Cli.Core.Models.Hal;

namespace OpenProject.Cli.Core.Services;

public sealed class ProjectService(IOpenProjectClient client) : IProjectService
{
    public async Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default)
    {
        var collection = await client.GetAsync<HalCollection<Project>>("/api/v3/projects", cancellationToken);
        return collection.Embedded?.Elements ?? [];
    }

    public async Task<Project> GetAsync(string idOrIdentifier, CancellationToken cancellationToken = default)
    {
        return await client.GetAsync<Project>($"/api/v3/projects/{idOrIdentifier}", cancellationToken);
    }

    public async Task<Project> CreateAsync(
        string name,
        string identifier,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["name"] = name,
            ["identifier"] = identifier,
        };

        if (!string.IsNullOrWhiteSpace(description))
        {
            payload["description"] = new Dictionary<string, string?>
            {
                ["format"] = "markdown",
                ["raw"] = description,
            };
        }

        return await client.PostAsync<Dictionary<string, object?>, Project>(
            "/api/v3/projects",
            payload,
            cancellationToken);
    }
}
