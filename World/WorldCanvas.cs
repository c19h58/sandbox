using Godot;
using SandBox.Modules.Elements;
using SandBox.Simulation;

namespace SandBox.World;

/// <summary>
/// Renders the element grid and converts mouse input into world cells.
/// Contains no simulation rules.
/// </summary>
public partial class WorldCanvas : Control
{
    [Export] public int GridStep { get; set; } = 8;
    [Export] public Color BackgroundColor { get; set; } = new(0.098f, 0.109f, 0.129f);
    [Export] public Color OutsideColor { get; set; } = new(0.06f, 0.068f, 0.08f);
    [Export] public Color GridColor { get; set; } = new(0.16f, 0.18f, 0.212f);
    [Export] public Color BorderColor { get; set; } = new(0.286f, 0.325f, 0.388f);

    public ElementType ActiveElement { get; set; } = ElementType.Wall;
    public CanvasTool ActiveTool { get; set; } = CanvasTool.None;

    private WorldController? _world;
    private Image? _image;
    private ImageTexture? _texture;
    private Label? _hint;
    private int _lastRevision = -1;
    private bool _isPainting;
    private Vector2I? _lastCell;

    public override void _Ready()
    {
        TextureFilter = TextureFilterEnum.Nearest;
        Resized += QueueRedraw;
        _hint = GetNodeOrNull<Label>("Hint");
    }

    public void Bind(WorldController world)
    {
        _world = world;
        _image = Image.CreateEmpty(world.Width, world.Height, false, Image.Format.Rgba8);
        _texture = ImageTexture.CreateFromImage(_image);
        _lastRevision = -1;
        UpdateTexture();
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (_world == null || _world.Grid.Revision == _lastRevision)
        {
            return;
        }

        UpdateTexture();
        QueueRedraw();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (_world == null)
        {
            return;
        }

        if (@event is InputEventMouseButton button && button.ButtonIndex == MouseButton.Left)
        {
            if (button.Pressed)
            {
                _isPainting = true;
                _lastCell = null;
                PaintAt(button.Position);
            }
            else
            {
                _isPainting = false;
                _lastCell = null;
            }

            AcceptEvent();
            return;
        }

        if (@event is InputEventMouseMotion motion && _isPainting)
        {
            PaintAt(motion.Position);
            AcceptEvent();
        }
    }

    public bool TryGetCell(Vector2 localPosition, out Vector2I cell)
    {
        cell = default;

        if (_world == null)
        {
            return false;
        }

        var scale = GetWorldScale();
        var offset = GetWorldOffset(scale);
        var worldPosition = (localPosition - offset) / scale;
        var x = Mathf.FloorToInt(worldPosition.X);
        var y = Mathf.FloorToInt(worldPosition.Y);

        if (x < 0 || y < 0 || x >= _world.Width || y >= _world.Height)
        {
            return false;
        }

        cell = new Vector2I(x, y);
        return true;
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), OutsideColor);

        if (_world == null || _texture == null)
        {
            return;
        }

        var scale = GetWorldScale();
        var offset = GetWorldOffset(scale);
        var worldSize = new Vector2(_world.Width, _world.Height) * scale;
        var worldRect = new Rect2(offset, worldSize);

        DrawRect(worldRect, BackgroundColor);
        DrawTextureRect(_texture, worldRect, false);

        var step = Mathf.Max(1, GridStep);

        for (var x = 0; x <= _world.Width; x += step)
        {
            var lineX = offset.X + x * scale;
            DrawLine(new Vector2(lineX, offset.Y), new Vector2(lineX, offset.Y + worldSize.Y), GridColor);
        }

        for (var y = 0; y <= _world.Height; y += step)
        {
            var lineY = offset.Y + y * scale;
            DrawLine(new Vector2(offset.X, lineY), new Vector2(offset.X + worldSize.X, lineY), GridColor);
        }

        DrawRect(worldRect, BorderColor, false, 2f);
    }

    private void PaintAt(Vector2 localPosition)
    {
        if (!TryGetCell(localPosition, out var cell))
        {
            return;
        }

        _hint?.Hide();

        if (_lastCell is { } previous)
        {
            PaintLine(previous, cell);
        }
        else
        {
            PaintCell(cell);
        }

        _lastCell = cell;
    }

    private void PaintLine(Vector2I from, Vector2I to)
    {
        var steps = Mathf.Max(Mathf.Abs(to.X - from.X), Mathf.Abs(to.Y - from.Y));

        for (var i = 0; i <= steps; i++)
        {
            var t = steps == 0 ? 0f : (float)i / steps;
            var x = Mathf.RoundToInt(Mathf.Lerp(from.X, to.X, t));
            var y = Mathf.RoundToInt(Mathf.Lerp(from.Y, to.Y, t));
            PaintCell(new Vector2I(x, y));
        }
    }

    private void PaintCell(Vector2I cell)
    {
        if (_world == null)
        {
            return;
        }

        if (ActiveTool == CanvasTool.Brush)
        {
            var definition = _world.Modules.Get(ActiveElement);
            _world.Paint(cell, ActiveElement, definition.BrushRadius);
        }
        else if (ActiveTool == CanvasTool.Eraser)
        {
            _world.Erase(cell, 3);
        }
    }

    private void UpdateTexture()
    {
        if (_world == null || _image == null || _texture == null)
        {
            return;
        }

        for (var y = 0; y < _world.Height; y++)
        {
            for (var x = 0; x < _world.Width; x++)
            {
                _image.SetPixel(x, y, GetCellColor(_world.Grid.GetCell(x, y), x, y));
            }
        }

        _texture.Update(_image);
        _lastRevision = _world.Grid.Revision;
    }

    private Color GetCellColor(Cell cell, int x, int y)
    {
        if (cell.Type == ElementType.Empty)
        {
            return Colors.Transparent;
        }

        var baseColor = _world!.Modules.Get(cell.Type).Color;

        if (cell.Type == ElementType.Fire)
        {
            var heat = Mathf.Clamp(cell.Life / WorldSimulation.BurningFuelLifetime, 0f, 1f);
            return Shade(new Color(1f, 0.3f + 0.6f * heat, 0.08f), x, y, 0.12f);
        }

        return Shade(baseColor, x, y, 0.08f);
    }

    private static Color Shade(Color color, int x, int y, float amount)
    {
        var hash = (x * 73856093) ^ (y * 19349663);
        var factor = 1f - amount + (hash & 0xFF) / 255f * amount * 2f;

        return new Color(
            Mathf.Clamp(color.R * factor, 0f, 1f),
            Mathf.Clamp(color.G * factor, 0f, 1f),
            Mathf.Clamp(color.B * factor, 0f, 1f),
            color.A);
    }

    private float GetWorldScale()
    {
        if (_world == null || Size.X <= 0f || Size.Y <= 0f)
        {
            return 1f;
        }

        return Mathf.Min(Size.X / _world.Width, Size.Y / _world.Height);
    }

    private Vector2 GetWorldOffset(float scale)
    {
        if (_world == null)
        {
            return Vector2.Zero;
        }

        var worldSize = new Vector2(_world.Width, _world.Height) * scale;
        return (Size - worldSize) * 0.5f;
    }
}
