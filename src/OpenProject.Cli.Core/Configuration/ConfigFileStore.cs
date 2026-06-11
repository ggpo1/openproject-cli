using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenProject.Cli.Core.Configuration;

public sealed class ConfigFileStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly string _configDirectory;
    private readonly string _configFilePath;

    public ConfigFileStore(string? configFilePath = null)
    {
        if (!string.IsNullOrWhiteSpace(configFilePath))
        {
            _configFilePath = configFilePath;
            _configDirectory = Path.GetDirectoryName(configFilePath)!;
            return;
        }

        _configDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".openproject-cli");
        _configFilePath = Path.Combine(_configDirectory, "config.json");
    }

    public string ConfigFilePath => _configFilePath;

    public OpenProjectOptions Load()
    {
        if (!File.Exists(_configFilePath))
        {
            return new OpenProjectOptions();
        }

        var json = File.ReadAllText(_configFilePath);
        return JsonSerializer.Deserialize<OpenProjectOptions>(json, JsonOptions) ?? new OpenProjectOptions();
    }

    public void Save(OpenProjectOptions options)
    {
        Directory.CreateDirectory(_configDirectory);

        var json = JsonSerializer.Serialize(options, JsonOptions);
        File.WriteAllText(_configFilePath, json);
    }
}
