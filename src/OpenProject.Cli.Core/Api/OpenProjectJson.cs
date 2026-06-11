using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenProject.Cli.Core.Api;

internal static class OpenProjectJson
{
    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };
}
