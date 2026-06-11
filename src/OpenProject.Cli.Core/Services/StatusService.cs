using OpenProject.Cli.Core.Api;
using OpenProject.Cli.Core.Models;
using OpenProject.Cli.Core.Models.Hal;

namespace OpenProject.Cli.Core.Services;

public sealed class StatusService(IOpenProjectClient client) : IStatusService
{
    public async Task<IReadOnlyList<Status>> ListAsync(CancellationToken cancellationToken = default)
    {
        var collection = await client.GetAsync<HalCollection<Status>>("/api/v3/statuses", cancellationToken);
        return collection.Embedded?.Elements ?? [];
    }
}
