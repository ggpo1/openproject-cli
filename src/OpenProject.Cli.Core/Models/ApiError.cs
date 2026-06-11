using System.Text.Json.Serialization;

namespace OpenProject.Cli.Core.Models;

public sealed class ApiErrorResponse
{
    [JsonPropertyName("_type")]
    public string? Type { get; set; }

    [JsonPropertyName("errorIdentifier")]
    public string? ErrorIdentifier { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("_embedded")]
    public ApiErrorEmbedded? Embedded { get; set; }
}

public sealed class ApiErrorEmbedded
{
    [JsonPropertyName("details")]
    public ApiErrorDetails? Details { get; set; }
}

public sealed class ApiErrorDetails
{
    [JsonPropertyName("attribute")]
    public string? Attribute { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
