using System;
using SandBox.Modules;
using SandBox.Modules.Elements;

namespace SandBox.Simulation;

/// <summary>
/// Minimal element simulation: fire burns out and ignites flammable
/// neighbours. Wall is never modified. New flammable elements can be
/// added through the registry.
/// </summary>
public sealed class WorldSimulation
{
    public const float TickInterval = 0.1f;
    public const float PlacedFireLifetime = 0.8f;
    public const float BurningFuelLifetime = 1.2f;

    private const float SpreadChance = 0.6f;

    private static readonly (int X, int Y)[] Neighbours =
    {
        (1, 0),
        (-1, 0),
        (0, 1),
        (0, -1),
    };

    private readonly WorldGrid _grid;
    private readonly ModuleRegistry _modules;
    private readonly Random _random = new();
    private readonly Cell[] _snapshot;

    public WorldSimulation(WorldGrid grid, ModuleRegistry modules)
    {
        _grid = grid;
        _modules = modules;
        _snapshot = new Cell[grid.Width * grid.Height];
    }

    public void Step(float delta)
    {
        _grid.CopyTo(_snapshot);

        for (var y = 0; y < _grid.Height; y++)
        {
            for (var x = 0; x < _grid.Width; x++)
            {
                var cell = _snapshot[y * _grid.Width + x];

                if (cell.Type != ElementType.Fire)
                {
                    continue;
                }

                var life = cell.Life - delta;

                if (life <= 0f)
                {
                    _grid.SetCell(x, y, cell.LeavesCoal ? ElementType.Coal : ElementType.Empty);
                    continue;
                }

                _grid.SetCell(x, y, ElementType.Fire, life, cell.LeavesCoal);
                TrySpreadFire(x, y);
            }
        }
    }

    private void TrySpreadFire(int x, int y)
    {
        foreach (var (dx, dy) in Neighbours)
        {
            var nx = x + dx;
            var ny = y + dy;
            var neighbour = _grid.GetCell(nx, ny);

            if (neighbour.Type == ElementType.Empty || neighbour.Type == ElementType.Fire)
            {
                continue;
            }

            if (!_modules.TryGet(neighbour.Type, out var definition) || definition.IsIndestructible || !definition.IsFlammable)
            {
                continue;
            }

            if (_random.NextDouble() > SpreadChance)
            {
                continue;
            }

            _grid.SetCell(
                nx,
                ny,
                ElementType.Fire,
                BurningFuelLifetime,
                leavesCoal: definition.BurnResult == ElementType.Coal);
        }
    }
}
