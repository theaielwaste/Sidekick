using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.Mac;

[SupportedOSPlatform(PlatformNames.Mac)]
public sealed class MacProcessProvider : IProcessProvider
{
    [DllImport("SidekickFocus")]
    private static extern int SidekickFocus();

    public bool IsSidekickInFocus => SidekickFocus() == 1;

    public bool IsPathOfExileInFocus => SidekickFocus() == 2;

    public string? ClientLogPath
    {
        get
        {
            var support = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support");
            string?[] paths =
            [
                Environment.GetEnvironmentVariable("SIDEKICK_CLIENT_LOG"),
                Path.Combine(support, "Path of Exile", "logs", "Client.txt"),
                Path.Combine(support, "Steam", "steamapps", "common", "Path of Exile", "logs", "Client.txt")
            ];
            return paths.FirstOrDefault(File.Exists);
        }
    }

    public Task Initialize() => Task.CompletedTask;
}
