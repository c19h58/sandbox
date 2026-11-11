using Godot;

namespace SandBox.World;

/// <summary>
/// Owns the state of the current world.
/// Simulation, storage and rendering systems will be attached here in later prototypes.
/// </summary>
public partial class WorldController : Node
{
    [Export] public string WorldName { get; set; } = "New World";
    [Export] public int Width { get; set; } = 256;
    [Export] public int Height { get; set; } = 256;
}
