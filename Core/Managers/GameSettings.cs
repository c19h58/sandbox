using Godot;

namespace SandBox.Core.Managers;

/// <summary>
/// In-memory user settings shared between screens.
/// Persistence is intentionally out of scope for Prototype 0.1.
/// </summary>
public partial class GameSettings : Node
{
    public float MasterVolume { get; set; } = 0.8f;
}
