using OpenProject.Cli.Core.Configuration;

namespace OpenProject.Cli.Tests;

public class ConfigFileStoreTests
{
    [Fact]
    public void SaveAndLoad_RoundTripsOptions()
    {
        var tempDirectory = Path.Combine(Path.GetTempPath(), $"op-cli-test-{Guid.NewGuid():N}");
        var configPath = Path.Combine(tempDirectory, "config.json");

        try
        {
            var store = new ConfigFileStore(configPath);
            var expected = new OpenProjectOptions
            {
                BaseUrl = "https://openproject.example.com",
                ApiKey = "opapi-test-key",
            };

            store.Save(expected);
            var actual = store.Load();

            Assert.Equal(expected.BaseUrl, actual.BaseUrl);
            Assert.Equal(expected.ApiKey, actual.ApiKey);
        }
        finally
        {
            if (Directory.Exists(tempDirectory))
            {
                Directory.Delete(tempDirectory, recursive: true);
            }
        }
    }
}
