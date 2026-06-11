using System.Text.Json.Serialization;

namespace OpenProject.Cli.Core.Models;

public sealed class FormattableField
{
    [JsonPropertyName("format")]
    public string? Format { get; set; }

    [JsonPropertyName("raw")]
    public string? Raw { get; set; }

    [JsonPropertyName("html")]
    public string? Html { get; set; }
}
