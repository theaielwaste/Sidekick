using System.Runtime.Versioning;
using Sidekick.Common.Platform.Input;

namespace Sidekick.Common.Platform.Mac;

/// <summary>
/// Does nothing: on macOS, the global hook keeps the hotkeys from reaching the game itself.
/// </summary>
[SupportedOSPlatform(PlatformNames.Mac)]
public class MacHotkeyBlocker : IHotkeyBlocker
{
    /// <inheritdoc/>
    public Task Initialize() => Task.CompletedTask;

    /// <inheritdoc/>
    public bool Suspend(IReadOnlyCollection<string> keyStrokes) => false;

    /// <inheritdoc/>
    public void Resume()
    {
    }

    /// <inheritdoc/>
    public IReadOnlyCollection<string> RemoveHeldModifiers(IReadOnlyCollection<string> keyStrokes) => keyStrokes;
}
