using OpenProject.Cli.Core.Models;

namespace OpenProject.Cli.Core.Services;

public interface IWorkPackageService
{
    Task<IReadOnlyList<WorkPackage>> ListAsync(
        string? project = null,
        string? filter = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default);

    Task<WorkPackage> GetAsync(int id, CancellationToken cancellationToken = default);

    Task<WorkPackage> CreateAsync(
        string project,
        string subject,
        string? description = null,
        int? typeId = null,
        int? statusId = null,
        int? assigneeId = null,
        CancellationToken cancellationToken = default);

    Task<WorkPackage> UpdateAsync(
        int id,
        string? subject = null,
        string? description = null,
        int? statusId = null,
        int? assigneeId = null,
        int? percentageDone = null,
        CancellationToken cancellationToken = default);
}
