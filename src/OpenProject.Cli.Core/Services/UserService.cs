using OpenProject.Cli.Core.Api;
using OpenProject.Cli.Core.Models;
using OpenProject.Cli.Core.Models.Hal;

namespace OpenProject.Cli.Core.Services;

public sealed class UserService(IOpenProjectClient client) : IUserService
{
    public async Task<User> GetCurrentAsync(CancellationToken cancellationToken = default)
    {
        return await client.GetAsync<User>("/api/v3/users/me", cancellationToken);
    }

    public async Task<IReadOnlyList<User>> ListAsync(CancellationToken cancellationToken = default)
    {
        var collection = await client.GetAsync<HalCollection<User>>("/api/v3/users", cancellationToken);
        return collection.Embedded?.Elements ?? [];
    }
}
