using System.Text.Json.Serialization;

namespace OpenProject.Cli.Core.Models.Hal;

public sealed class HalCollection<T>
{
    [JsonPropertyName("_type")]
    public string? Type { get; set; }

    [JsonPropertyName("total")]
    public int? Total { get; set; }

    [JsonPropertyName("count")]
    public int? Count { get; set; }

    [JsonPropertyName("_embedded")]
    public HalEmbedded<T>? Embedded { get; set; }

    [JsonPropertyName("_links")]
    public Dictionary<string, HalLink>? Links { get; set; }
}

public sealed class HalEmbedded<T>
{
    [JsonPropertyName("elements")]
    public List<T>? Elements { get; set; }
}
