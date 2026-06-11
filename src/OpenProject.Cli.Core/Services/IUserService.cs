using OpenProject.Cli.Core.Models;

namespace OpenProject.Cli.Core.Services;

public interface IUserService
{
    Task<User> GetCurrentAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<User>> ListAsync(CancellationToken cancellationToken = default);
}
