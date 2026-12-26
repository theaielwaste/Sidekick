using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.Mac;

/// <summary>
/// Detects game focus through AppKit and locates native and Steam client logs.
/// </summary>
[SupportedOSPlatform(PlatformNames.Mac)]
public sealed class MacProcessProvider : IProcessProvider
{
    [DllImport("SidekickFocus")]
    private static extern int SidekickFocus();

    /// <inheritdoc/>
    public bool IsSidekickInFocus => SidekickFocus() == 1;

    /// <inheritdoc/>
    public bool IsPathOfExileInFocus => SidekickFocus() == 2;

    /// <inheritdoc/>
    public string? ClientLogPath => FindClientLog(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        Environment.GetEnvironmentVariable("SIDEKICK_CLIENT_LOG"));

    internal static string? FindClientLog(string support, string? overridePath)
    {
        if (File.Exists(overridePath))
        {
            return overridePath;
        }

        // Both games can be installed. The active client normally writes the most recent log.
        var steam = Path.Combine(support, "Steam", "steamapps", "common");
        string[] paths =
        [
            Path.Combine(support, "Path of Exile 2", "Cache", "Logs", "Client.txt"),
            Path.Combine(support, "Path of Exile 2", "logs", "Client.txt"),
            Path.Combine(steam, "Path of Exile 2", "logs", "Client.txt"),
            Path.Combine(support, "Path of Exile", "Cache", "Logs", "Client.txt"),
            Path.Combine(support, "Path of Exile", "logs", "Client.txt"),
            Path.Combine(steam, "Path of Exile", "logs", "Client.txt")
        ];

        return paths.Where(File.Exists).MaxBy(File.GetLastWriteTimeUtc);
    }

    /// <inheritdoc/>
    public Task Initialize() => Task.CompletedTask;
}
