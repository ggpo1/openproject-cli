using System.Text.Json.Serialization;
using OpenProject.Cli.Core.Models.Hal;

namespace OpenProject.Cli.Core.Models;

public sealed class Status : HalResource
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("isClosed")]
    public bool IsClosed { get; set; }
}
