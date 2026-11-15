using Godot;

namespace SandBox.Core.Managers;

/// <summary>
/// In-memory user settings shared between screens.
/// Persistence is intentionally out of scope for Prototype 0.2.
/// </summary>
public partial class GameSettings : Node
{
    public float MasterVolume { get; set; } = 0.8f;

    /// <summary>
    /// Windowed resolution selected by the player. Kept separately because
    /// a fullscreen window reports the desktop size instead of the chosen one.
    /// </summary>
    public Vector2I WindowedSize { get; set; } = new(1280, 720);
}
