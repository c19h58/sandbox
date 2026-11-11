using Godot;

namespace SandBox.World;

/// <summary>
/// Neutral placeholder canvas: a grid background and a work-area border.
/// Real world rendering will replace the drawing logic in a later prototype.
/// </summary>
public partial class WorldCanvas : Control
{
    [Export] public int CellSize { get; set; } = 32;
    [Export] public Color BackgroundColor { get; set; } = new(0.098f, 0.109f, 0.129f);
    [Export] public Color GridColor { get; set; } = new(0.16f, 0.18f, 0.212f);
    [Export] public Color BorderColor { get; set; } = new(0.286f, 0.325f, 0.388f);

    public override void _Ready()
    {
        Resized += QueueRedraw;
    }

    public override void _Draw()
    {
        var size = Size;
        DrawRect(new Rect2(Vector2.Zero, size), BackgroundColor);

        if (CellSize > 0)
        {
            for (var x = CellSize; x < size.X; x += CellSize)
            {
                DrawLine(new Vector2(x, 0f), new Vector2(x, size.Y), GridColor);
            }

            for (var y = CellSize; y < size.Y; y += CellSize)
            {
                DrawLine(new Vector2(0f, y), new Vector2(size.X, y), GridColor);
            }
        }

        DrawRect(new Rect2(Vector2.Zero, size), BorderColor, false, 2f);
    }
}
