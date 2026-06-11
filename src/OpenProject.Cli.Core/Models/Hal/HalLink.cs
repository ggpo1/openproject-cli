using System.Text.Json.Serialization;

namespace OpenProject.Cli.Core.Models.Hal;

public sealed class HalLink
{
    [JsonPropertyName("href")]
    public string? Href { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("method")]
    public string? Method { get; set; }
}
