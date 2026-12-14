using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Platform.Mac;

/// <summary>
/// Opens folders with Launch Services, which starts Finder.
/// </summary>
[SupportedOSPlatform(PlatformNames.Mac)]
public class MacFolderProvider(ILogger<MacFolderProvider> logger) : IFolderProvider
{
    /// <inheritdoc />
    public void OpenDataFolderPath()
    {
        OpenFolder(SidekickPaths.GetDataFilePath());
    }

    /// <inheritdoc />
    public void OpenFolder(string path)
    {
        try
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true,
            };
            process.Start();
        }
        catch (Exception e)
        {
            logger.LogError(e, "[Folder] Failed to open the folder {Path}.", path);
        }
    }
}
