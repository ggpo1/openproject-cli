using OpenProject.Cli.Core.Models;

namespace OpenProject.Cli.Core.Services;

public interface IProjectService
{
    Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default);

    Task<Project> GetAsync(string idOrIdentifier, CancellationToken cancellationToken = default);

    Task<Project> CreateAsync(
        string name,
        string identifier,
        string? description = null,
        CancellationToken cancellationToken = default);
}
