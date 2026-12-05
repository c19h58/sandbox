using System;
using SandBox.Modules;
using SandBox.Modules.Elements;

namespace SandBox.Simulation;

public sealed class WorldSimulation
{
    public const float TickInterval = 0.05f;
    public const float PlacedFireLifetime = 0.8f;
    public const float BurningFuelLifetime = 1.2f;

    public const float CoalHeatDuration = 15f;

    private const float WoodSpreadChanceAtOriginalTick = 0.6f;
    private const float EvaporationTime = 2f;
    private const float MeltTime = 20f;
    private const float HeatedMeltTime = 4f;
    private const float TimerTolerance = 0.0001f;
    private static readonly (int X, int Y)[] Neighbours =
    {
        (1, 0),
        (-1, 0),
        (0, 1),
        (0, -1),
    };

    private static readonly (int X, int Y)[] WaterContacts =
    {
        (1, 0), (-1, 0), (0, 1), (0, -1),
        (1, 1), (1, -1), (-1, 1), (-1, -1),
    };

    private readonly WorldGrid _grid;
    private readonly ModuleRegistry _modules;
    private readonly Random _random = new();
    private readonly Cell[] _snapshot;
    private readonly bool[] _moved;
    private int _fallBottom;

    public event Action<int, int>? WaterEvaporated;

    public int FallBottom
    {
        get => _fallBottom;
        set => _fallBottom = Math.Clamp(value, 0, _grid.Height - 1);
    }

    public WorldSimulation(WorldGrid grid, ModuleRegistry modules)
    {
        _grid = grid;
        _modules = modules;
        _snapshot = new Cell[grid.Width * grid.Height];
        _moved = new bool[_snapshot.Length];
        FallBottom = grid.Height - 1;
    }

    public void Step(float delta)
    {
        _grid.CopyTo(_snapshot);
        var woodSpreadChance = 1 - Math.Pow(1 - WoodSpreadChanceAtOriginalTick, delta / 0.1f);

        for (var y = 0; y < _grid.Height; y++)
        {
            for (var x = 0; x < _grid.Width; x++)
            {
                var cell = SnapshotAt(x, y);
                if (cell.IsHot)
                {
                    cell.CoalHeat = Math.Max(0f, cell.CoalHeat - delta);
                    if (cell.CoalHeat <= TimerTolerance)
                    {
                        cell.CoalHeat = 0f;
                    }
                    _grid.SetCell(x, y, cell);
                }
            }
        }

        for (var y = 0; y < _grid.Height; y++)
        {
            for (var x = 0; x < _grid.Width; x++)
            {
                var cell = SnapshotAt(x, y);
                if (IsBurning(cell))
                {
                    UpdateFire(x, y, cell, delta, woodSpreadChance);
                }
            }
        }

        for (var y = 0; y < _grid.Height; y++)
        {
            for (var x = 0; x < _grid.Width; x++)
            {
                var cell = SnapshotAt(x, y);
                switch (cell.Type)
                {
                    case ElementType.Ice:
                        UpdateIce(x, y, cell, delta);
                        break;
                    case ElementType.Water:
                        UpdateWater(x, y, cell, delta);
                        break;
                }
            }
        }

        MoveMaterials();
    }

    private void UpdateFire(int x, int y, Cell cell, float delta, double woodSpreadChance)
    {
        if (cell.Type == ElementType.Fire &&
            (cell.LeavesCoal ? IsWoodProtectedByWater(x, y) : HasAdjacentWater(x, y)))
        {
            _grid.SetCell(x, y, cell.LeavesCoal ? ElementType.Wood : ElementType.Empty);
            return;
        }

        cell.Life -= delta;
        if (cell.Life <= TimerTolerance)
        {
            _grid.SetCell(x, y, cell.LeavesCoal
                ? new Cell(ElementType.Coal) { CoalHeat = CoalHeatDuration, Falls = true }
                : Cell.Empty);
            return;
        }

        _grid.SetCell(x, y, cell);

        foreach (var (dx, dy) in Neighbours)
        {
            var nx = x + dx;
            var ny = y + dy;
            var neighbour = _grid.GetCell(nx, ny);
            if (neighbour.Type == ElementType.Coal || neighbour.Type == ElementType.Oil
                || (neighbour.Type == ElementType.Wood && _random.NextDouble() <= woodSpreadChance))
            {
                ApplyFire(nx, ny);
            }
        }
    }

    public void ApplyFire(int x, int y)
    {
        var cell = _grid.GetCell(x, y);
        if (cell.Type == ElementType.Wood && IsWoodProtectedByWater(x, y))
        {
            return;
        }

        switch (cell.Type)
        {
            case ElementType.Coal:
                if (cell.CoalHeat < CoalHeatDuration)
                {
                    cell.CoalHeat = CoalHeatDuration;
                    _grid.SetCell(x, y, cell);
                }
                return;
            case ElementType.Oil:
                if (!IsBurning(cell))
                {
                    _grid.SetCell(x, y, ElementType.Oil, BurningFuelLifetime);
                }
                return;
            case ElementType.Water:
            case ElementType.Ice:
                return;
            case ElementType.Fire:
                return;
        }

        if (_modules.TryGet(cell.Type, out var definition))
        {
            if (definition.IsIndestructible)
            {
                return;
            }

            if (definition.IsFlammable)
            {
                _grid.SetCell(x, y, ElementType.Fire, BurningFuelLifetime,
                    leavesCoal: definition.BurnResult == ElementType.Coal);
                return;
            }
        }

        _grid.SetCell(x, y, ElementType.Fire, PlacedFireLifetime);
    }

    private void UpdateIce(int x, int y, Cell cell, float delta)
    {
        var meltTime = MeltTime;
        foreach (var (dx, dy) in Neighbours)
        {
            var neighbour = SnapshotAt(x + dx, y + dy);
            if (IsBurning(neighbour) || neighbour.IsHot)
            {
                meltTime = HeatedMeltTime;
                break;
            }
        }

        var progress = cell.ReactionProgress + delta / meltTime;
        if (progress >= 1f - TimerTolerance)
        {
            _grid.SetCell(x, y, ElementType.Water);
        }
        else
        {
            _grid.SetReactionProgress(x, y, progress);
        }
    }

    private void UpdateWater(int x, int y, Cell cell, float delta)
    {
        foreach (var (dx, dy) in WaterContacts)
        {
            if (!SnapshotAt(x + dx, y + dy).IsHot)
            {
                continue;
            }

            var contactTime = cell.ReactionProgress + delta;
            if (contactTime < EvaporationTime - TimerTolerance)
            {
                _grid.SetReactionProgress(x, y, contactTime);
                return;
            }

            _grid.SetCell(x, y, Cell.Empty);
            WaterEvaporated?.Invoke(x, y);
            return;
        }

        if (cell.ReactionProgress > 0f)
        {
            _grid.SetReactionProgress(x, y, 0f);
        }
    }

    private bool IsWoodProtectedByWater(int x, int y)
    {
        if (HasAdjacentWater(x, y))
        {
            return true;
        }

        // Water on both sides of a higher cross-section can cover wood below it.
        do
        {
            if (HasWaterAtWoodEdge(x, y, -1) && HasWaterAtWoodEdge(x, y, 1))
            {
                return true;
            }

            y--;
        }
        while (IsWood(_grid.GetCell(x, y)));

        return _grid.GetCell(x, y).Type == ElementType.Water;
    }

    private bool HasWaterAtWoodEdge(int x, int y, int direction)
    {
        Cell cell;
        do
        {
            x += direction;
            cell = _grid.GetCell(x, y);
        }
        while (IsWood(cell));

        return cell.Type == ElementType.Water;
    }

    private static bool IsWood(Cell cell) =>
        cell.Type == ElementType.Wood || (cell.Type == ElementType.Fire && cell.LeavesCoal);

    private bool HasAdjacentWater(int x, int y)
    {
        foreach (var (dx, dy) in Neighbours)
        {
            if (_grid.GetCell(x + dx, y + dy).Type == ElementType.Water)
            {
                return true;
            }
        }

        return false;
    }

    private void MoveMaterials()
    {
        Array.Clear(_moved);
        var bottom = FallBottom;
        for (var y = bottom; y >= 0; y--)
        {
            var direction = _random.Next(2) == 0 ? 1 : -1;
            var start = direction == 1 ? 0 : _grid.Width - 1;
            for (var x = start; x >= 0 && x < _grid.Width; x += direction)
            {
                var cell = _grid.GetCell(x, y);
                if (cell.Type == ElementType.Coal && cell.Falls)
                {
                    if (y < bottom)
                    {
                        var below = _grid.GetCell(x, y + 1);
                        if (below.Type == ElementType.Empty || Density(below) > 0)
                        {
                            _grid.SetCell(x, y + 1, cell);
                            _grid.SetCell(x, y, below);
                        }
                    }

                    continue;
                }

                if (Density(cell) == 0 || _moved[y * _grid.Width + x])
                {
                    continue;
                }

                var side = _random.Next(2) == 0 ? 1 : -1;
                if (y < bottom &&
                    (TryMoveLiquid(x, y, x, y + 1, cell)
                    || TryMoveLiquid(x, y, x + side, y + 1, cell)
                    || TryMoveLiquid(x, y, x - side, y + 1, cell)))
                {
                    continue;
                }

                if (!TryMoveLiquid(x, y, x + side, y, cell))
                {
                    TryMoveLiquid(x, y, x - side, y, cell);
                }
            }
        }
    }

    private bool TryMoveLiquid(int x, int y, int nx, int ny, Cell cell)
    {
        if (!_grid.IsInside(nx, ny))
        {
            return false;
        }

        if (nx != x && ny != y && IsSolid(_grid.GetCell(nx, y)) && IsSolid(_grid.GetCell(x, ny)))
        {
            return false;
        }

        var target = _grid.GetCell(nx, ny);
        var targetDensity = Density(target);
        if (target.Type != ElementType.Empty &&
            (_moved[ny * _grid.Width + nx] || ny == y || targetDensity == 0 || Density(cell) <= targetDensity))
        {
            return false;
        }

        _grid.SetCell(nx, ny, cell);
        _grid.SetCell(x, y, target);
        _moved[ny * _grid.Width + nx] = true;
        _moved[y * _grid.Width + x] = true;
        return true;
    }

    private static bool IsSolid(Cell cell) =>
        cell.Type is ElementType.Wall or ElementType.Ice or ElementType.Coal || IsWood(cell);

    private Cell SnapshotAt(int x, int y)
        => _grid.IsInside(x, y) ? _snapshot[y * _grid.Width + x] : Cell.Empty;

    private static bool IsBurning(Cell cell)
        => (cell.Type == ElementType.Fire || cell.Type == ElementType.Oil) && cell.Life > 0f;

    private static int Density(Cell cell) => cell.Type switch
    {
        ElementType.Water => 2,
        ElementType.Oil => 1,
        _ => 0,
    };
}
