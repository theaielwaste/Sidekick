using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Platform.Mac;

/// <summary>
/// Opens URLs with Launch Services, which starts the default browser.
/// </summary>
[SupportedOSPlatform(PlatformNames.Mac)]
public class MacBrowserProvider(ILogger<MacBrowserProvider> logger) : IBrowserProvider
{
    /// <inheritdoc />
    public void OpenUri(Uri uri)
    {
        logger.LogInformation("[Browser] Opening: {uri}", uri.AbsoluteUri);

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = uri.AbsoluteUri,
                UseShellExecute = true,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Browser] Failed to open URL: {uri}", uri.AbsoluteUri);
        }
    }
}
