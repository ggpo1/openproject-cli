using OpenProject.Cli.Core.Configuration;

namespace OpenProject.Cli.Tests;

public class OpenProjectOptionsTests
{
    [Fact]
    public void Validate_Throws_WhenApiKeyMissing()
    {
        var options = new OpenProjectOptions { BaseUrl = "https://example.com" };

        var exception = Assert.Throws<InvalidOperationException>(() => options.Validate());

        Assert.Contains("API key", exception.Message);
    }

    [Fact]
    public void GetBaseUri_TrimsTrailingSlash()
    {
        var options = new OpenProjectOptions { BaseUrl = "https://example.com/" };

        Assert.Equal("https://example.com/", options.GetBaseUri().AbsoluteUri);
    }
}
