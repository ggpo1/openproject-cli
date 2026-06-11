using OpenProject.Cli.Core.Models;

namespace OpenProject.Cli.Core.Services;

public interface IStatusService
{
    Task<IReadOnlyList<Status>> ListAsync(CancellationToken cancellationToken = default);
}
