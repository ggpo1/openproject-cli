using System.Text.Json.Serialization;

namespace OpenProject.Cli.Core.Models.Hal;

public abstract class HalResource
{
    [JsonPropertyName("_type")]
    public string? Type { get; set; }

    [JsonPropertyName("_links")]
    public Dictionary<string, HalLink>? Links { get; set; }
}
