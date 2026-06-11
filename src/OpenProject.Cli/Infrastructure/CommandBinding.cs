using System.CommandLine;
using System.CommandLine.Invocation;
using System.CommandLine.Parsing;

namespace OpenProject.Cli.Infrastructure;

public static class CommandBinding
{
    public static void SetApiHandler(
        this Command command,
        Option<string?> urlOption,
        Option<string?> apiKeyOption,
        Func<string?, string?, CancellationToken, Task> handler)
    {
        command.SetHandler((InvocationContext context) =>
        {
            var parseResult = context.ParseResult;
            var url = parseResult.GetValueForOption(urlOption);
            var apiKey = parseResult.GetValueForOption(apiKeyOption);
            return handler(url, apiKey, context.GetCancellationToken());
        });
    }

    public static ParseResult GetParseResult(this InvocationContext context) => context.ParseResult;
}
