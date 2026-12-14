using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.Mac;

/// <summary>
/// Does nothing: on macOS, the overlay's Topmost keeps it above the game, and the global hook knows where clicks happen.
/// </summary>
[SupportedOSPlatform(PlatformNames.Mac)]
public class MacOverlayProvider : IOverlayProvider
{
    /// <inheritdoc/>
    public bool IsGameAboveWindows => false;

    /// <inheritdoc/>
    public bool StackAboveGame(nint handle, string? handleDescriptor) => false;

    /// <inheritdoc/>
    public void StackNormally(nint handle, string? handleDescriptor)
    {
    }

    /// <inheritdoc/>
    public bool IsMousePositionKnown(int x, int y) => true;
}
