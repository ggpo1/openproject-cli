using System.CommandLine;
using OpenProject.Cli.Core.Configuration;

namespace OpenProject.Cli.Commands;

public static class ConfigCommands
{
    public static Command Create()
    {
        var configCommand = new Command("config", "Manage CLI configuration");

        var initCommand = new Command("init", "Create or update the local configuration file");
        var urlOption = new Option<string?>(
            new[] { "--url", "-u" },
            () => OpenProjectOptions.DefaultBaseUrl,
            "OpenProject instance URL");
        var apiKeyOption = new Option<string?>(
            new[] { "--api-key", "-k" },
            "OpenProject API key (from My account -> Access tokens)");
        initCommand.AddOption(urlOption);
        initCommand.AddOption(apiKeyOption);
        initCommand.SetHandler(Init, urlOption, apiKeyOption);

        var showCommand = new Command("show", "Show current configuration");
        showCommand.SetHandler(Show);

        var pathCommand = new Command("path", "Print configuration file path");
        pathCommand.SetHandler(PrintPath);

        configCommand.AddCommand(initCommand);
        configCommand.AddCommand(showCommand);
        configCommand.AddCommand(pathCommand);

        return configCommand;
    }

    private static void Init(string? url, string? apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.Error.WriteLine("API key is required. Use --api-key.");
            Environment.ExitCode = 1;
            return;
        }

        var store = new ConfigFileStore();
        store.Save(new OpenProjectOptions
        {
            BaseUrl = url ?? OpenProjectOptions.DefaultBaseUrl,
            ApiKey = apiKey,
        });

        Console.WriteLine($"Configuration saved to {store.ConfigFilePath}");
    }

    private static void Show()
    {
        var store = new ConfigFileStore();
        var options = store.Load();
        var envUrl = Environment.GetEnvironmentVariable("OPENPROJECT_URL");
        var envApiKey = Environment.GetEnvironmentVariable("OPENPROJECT_API_KEY");

        Console.WriteLine($"Config file: {store.ConfigFilePath}");
        Console.WriteLine($"Base URL:    {envUrl ?? options.BaseUrl ?? OpenProjectOptions.DefaultBaseUrl}");
        Console.WriteLine($"API key:     {MaskSecret(envApiKey ?? options.ApiKey)}");

        if (!string.IsNullOrWhiteSpace(envUrl) || !string.IsNullOrWhiteSpace(envApiKey))
        {
            Console.WriteLine();
            Console.WriteLine("Environment variables override config file values.");
        }
    }

    private static void PrintPath()
    {
        var store = new ConfigFileStore();
        Console.WriteLine(store.ConfigFilePath);
    }

    private static string MaskSecret(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "(not set)";
        }

        if (value.Length <= 8)
        {
            return "****";
        }

        return $"{value[..4]}...{value[^4..]}";
    }
}
