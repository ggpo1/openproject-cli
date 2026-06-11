namespace OpenProject.Cli.Core.Configuration;

public sealed class OpenProjectOptions
{
    public const string SectionName = "OpenProject";
    public const string DefaultBaseUrl = "https://openproject.test.test";

    public string BaseUrl { get; set; } = DefaultBaseUrl;

    public string? ApiKey { get; set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(BaseUrl))
        {
            throw new InvalidOperationException("OpenProject base URL is not configured.");
        }

        if (string.IsNullOrWhiteSpace(ApiKey))
        {
            throw new InvalidOperationException(
                "OpenProject API key is not configured. " +
                "Run `op config init` or set OPENPROJECT_API_KEY.");
        }
    }

    public Uri GetBaseUri() => new(BaseUrl.TrimEnd('/'));
}
