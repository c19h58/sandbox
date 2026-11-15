using Godot;
using SandBox.Modules;
using SandBox.Modules.Elements;
using SandBox.Simulation;

namespace SandBox.World;

/// <summary>
/// Owns the current world: element registry, grid and simulation loop.
/// </summary>
public partial class WorldController : Node
{
    [Export] public string WorldName { get; set; } = "New World";
    [Export] public int Width { get; set; } = 256;
    [Export] public int Height { get; set; } = 160;

    public ModuleRegistry Modules { get; private set; } = null!;
    public WorldGrid Grid { get; private set; } = null!;
    public WorldSimulation Simulation { get; private set; } = null!;

    private double _accumulator;

    public override void _Ready()
    {
        Modules = ElementCatalog.CreateRegistry();
        Grid = new WorldGrid(Width, Height);
        Simulation = new WorldSimulation(Grid, Modules);
    }

    public override void _Process(double delta)
    {
        _accumulator += delta;

        var steps = 0;
        while (_accumulator >= WorldSimulation.TickInterval && steps < 5)
        {
            Simulation.Step(WorldSimulation.TickInterval);
            _accumulator -= WorldSimulation.TickInterval;
            steps++;
        }

        if (_accumulator > WorldSimulation.TickInterval * 5)
        {
            _accumulator = 0;
        }
    }

    public void Paint(Vector2I cell, ElementType type, int radius)
    {
        if (type != ElementType.Fire)
        {
            Grid.FillCircle(cell.X, cell.Y, radius, type);
            return;
        }

        var radiusSquared = radius * radius;

        for (var y = cell.Y - radius; y <= cell.Y + radius; y++)
        {
            for (var x = cell.X - radius; x <= cell.X + radius; x++)
            {
                var dx = x - cell.X;
                var dy = y - cell.Y;

                if (dx * dx + dy * dy > radiusSquared)
                {
                    continue;
                }

                var existing = Grid.GetCell(x, y);
                var leavesCoal = false;
                var life = WorldSimulation.PlacedFireLifetime;

                if (existing.Type != ElementType.Empty && Modules.TryGet(existing.Type, out var definition))
                {
                    if (definition.IsIndestructible)
                    {
                        continue;
                    }

                    if (definition.IsFlammable)
                    {
                        leavesCoal = definition.BurnResult == ElementType.Coal;
                        life = WorldSimulation.BurningFuelLifetime;
                    }
                }

                Grid.SetCell(x, y, ElementType.Fire, life, leavesCoal);
            }
        }
    }

    public void Erase(Vector2I cell, int radius)
    {
        Grid.FillCircle(cell.X, cell.Y, radius, ElementType.Empty);
    }
}
