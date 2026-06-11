using System.CommandLine;
using OpenProject.Cli.Commands;

var urlOption = new Option<string?>(
    new[] { "--url", "-u" },
    "Override OpenProject instance URL");
var apiKeyOption = new Option<string?>(
    new[] { "--api-key", "-k" },
    "Override API key for this invocation");

var rootCommand = new RootCommand("OpenProject CLI — manage projects and work packages from the terminal");
rootCommand.AddGlobalOption(urlOption);
rootCommand.AddGlobalOption(apiKeyOption);

rootCommand.AddCommand(ConfigCommands.Create());
rootCommand.AddCommand(PingCommand.Create(urlOption, apiKeyOption));
rootCommand.AddCommand(ProjectCommands.Create(urlOption, apiKeyOption));
rootCommand.AddCommand(WorkPackageCommands.Create(urlOption, apiKeyOption));
rootCommand.AddCommand(UserCommands.Create(urlOption, apiKeyOption));
rootCommand.AddCommand(StatusCommands.Create(urlOption, apiKeyOption));

return await rootCommand.InvokeAsync(args);
