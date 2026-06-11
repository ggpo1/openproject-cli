using Microsoft.Extensions.DependencyInjection;
using OpenProject.Cli.Core.Output;

namespace OpenProject.Cli.Infrastructure;

public static class CommandHandler
{
    public static async Task RunAsync(
        IServiceProvider services,
        Func<IServiceProvider, CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = services.CreateScope();
            await action(scope.ServiceProvider, cancellationToken);
        }
        catch (Exception ex)
        {
            OutputFormatter.WriteError(ex);
            Environment.ExitCode = 1;
        }
    }
}
