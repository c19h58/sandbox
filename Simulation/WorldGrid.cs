using System;
using SandBox.Modules.Elements;

namespace SandBox.Simulation;

/// <summary>
/// Storage for the element grid. Knows nothing about simulation rules
/// or rendering; it only stores cells and tracks revisions.
/// </summary>
public sealed class WorldGrid
{
    private readonly Cell[] _cells;

    public int Width { get; }
    public int Height { get; }
    public int Revision { get; private set; }

    public WorldGrid(int width, int height)
    {
        Width = width;
        Height = height;
        _cells = new Cell[width * height];
    }

    public bool IsInside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

    public Cell GetCell(int x, int y) => IsInside(x, y) ? _cells[y * Width + x] : Cell.Empty;

    public void SetCell(int x, int y, ElementType type, float life = 0f, bool leavesCoal = false)
        => SetCell(x, y, new Cell(type, life, leavesCoal));

    public void SetCell(int x, int y, Cell cell)
    {
        if (!IsInside(x, y))
        {
            return;
        }

        _cells[y * Width + x] = cell;
        Revision++;
    }

    // Timer progress does not alter the visible cell.
    public void SetReactionProgress(int x, int y, float progress)
    {
        _cells[y * Width + x].ReactionProgress = progress;
    }

    public void FillCircle(int centerX, int centerY, int radius, ElementType type, float life = 0f)
    {
        var radiusSquared = radius * radius;

        for (var y = centerY - radius; y <= centerY + radius; y++)
        {
            for (var x = centerX - radius; x <= centerX + radius; x++)
            {
                var dx = x - centerX;
                var dy = y - centerY;

                if (dx * dx + dy * dy > radiusSquared)
                {
                    continue;
                }

                SetCell(x, y, type, life);
            }
        }
    }

    public void CopyTo(Cell[] destination)
    {
        Array.Copy(_cells, destination, _cells.Length);
    }
}
