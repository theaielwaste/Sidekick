using Sidekick.Common.Platform.Mac;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

/// <summary>
/// Exercises automatic discovery without touching a player's real logs or environment.
/// </summary>
public class MacProcessProviderTests
{
    /// <summary>
    /// Covers the native Mac client and both games' Steam and standalone installations.
    /// </summary>
    [Theory]
    [InlineData("Path of Exile 2/Cache/Logs")]
    [InlineData("Path of Exile 2/logs")]
    [InlineData("Steam/steamapps/common/Path of Exile 2/logs")]
    [InlineData("Path of Exile/Cache/Logs")]
    [InlineData("Path of Exile/logs")]
    [InlineData("Steam/steamapps/common/Path of Exile/logs")]
    public void FindClientLog_FallsBackFromMissingOverride(string relativePath)
    {
        if (!OperatingSystem.IsMacOS()) return;

        var root = Directory.CreateTempSubdirectory();
        try
        {
            Assert.Null(MacProcessProvider.FindClientLog(root.FullName, null));
            var log = CreateLog(root.FullName, relativePath);
            Assert.Equal(log, MacProcessProvider.FindClientLog(root.FullName, Path.Combine(root.FullName, "missing")));
        }
        finally
        {
            root.Delete(true);
        }
    }

    /// <summary>
    /// A valid override takes precedence even when the other game wrote a newer log.
    /// </summary>
    [Fact]
    public void FindClientLog_PrefersOverrideThenMostRecentGame()
    {
        if (!OperatingSystem.IsMacOS()) return;

        var root = Directory.CreateTempSubdirectory();
        try
        {
            var poe2 = CreateLog(root.FullName, "Path of Exile 2/Cache/Logs");
            var poe1 = CreateLog(root.FullName, "Path of Exile/logs");
            File.SetLastWriteTimeUtc(poe2, DateTime.UtcNow.AddHours(-1));

            Assert.Equal(poe1, MacProcessProvider.FindClientLog(root.FullName, null));
            Assert.Equal(poe2, MacProcessProvider.FindClientLog(root.FullName, poe2));
        }
        finally
        {
            root.Delete(true);
        }
    }

    private static string CreateLog(string root, string relativePath)
    {
        var directory = Directory.CreateDirectory(Path.Combine(root, relativePath));
        var path = Path.Combine(directory.FullName, "Client.txt");
        File.WriteAllText(path, string.Empty);
        return path;
    }
}
