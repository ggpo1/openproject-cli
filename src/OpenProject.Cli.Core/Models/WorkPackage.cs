using System.Text.Json.Serialization;
using OpenProject.Cli.Core.Models.Hal;

namespace OpenProject.Cli.Core.Models;

public sealed class WorkPackage : HalResource
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("subject")]
    public string? Subject { get; set; }

    [JsonPropertyName("description")]
    public FormattableField? Description { get; set; }

    [JsonPropertyName("lockVersion")]
    public int? LockVersion { get; set; }

    [JsonPropertyName("percentageDone")]
    public int? PercentageDone { get; set; }

    [JsonPropertyName("startDate")]
    public string? StartDate { get; set; }

    [JsonPropertyName("dueDate")]
    public string? DueDate { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; set; }
}
