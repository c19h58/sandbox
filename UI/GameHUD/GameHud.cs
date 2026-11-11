using Godot;
using SandBox.Core.Managers;
using SandBox.World;

namespace SandBox.UI.GameHUD;

/// <summary>
/// Connects the game screen widgets with the current world state.
/// Contains UI logic only; simulation lives outside the HUD.
/// </summary>
public partial class GameHud : Control
{
    private WorldController _world = null!;
    private Control _workArea = null!;
    private Label _fpsLabel = null!;
    private Label _cursorLabel = null!;
    private Label _statusLabel = null!;
    private Label _toolLabel = null!;

    public override void _Ready()
    {
        _world = GetNode<WorldController>("World");
        _workArea = GetNode<Control>("%WorkArea");
        _fpsLabel = GetNode<Label>("%FpsLabel");
        _cursorLabel = GetNode<Label>("%CursorLabel");
        _statusLabel = GetNode<Label>("%StatusLabel");
        _toolLabel = GetNode<Label>("%ToolName");

        GetNode<Label>("%WorldTitle").Text = _world.WorldName;
        GetNode<Label>("%WorldSizeLabel").Text = $"World: {_world.Width} x {_world.Height}";

        var router = GetNode<SceneRouter>("/root/SceneRouter");
        var pauseMenu = GetNode<PauseMenu>("%PauseMenu");

        GetNode<Button>("%PauseButton").Pressed += pauseMenu.Open;
        GetNode<Button>("%SettingsButton").Pressed += () => router.OpenSettings(SceneRouter.GameScene);
        GetNode<Button>("%SaveButton").Pressed += OnSavePressed;

        var categorySelect = GetNode<OptionButton>("%CategorySelect");
        categorySelect.AddItem("All");
        categorySelect.Selected = 0;

        BindTool("%CursorButton", "Cursor");
        BindTool("%BrushButton", "Brush");
        BindTool("%EraserButton", "Eraser");
        BindTool("%MoveButton", "Move");
    }

    public override void _Process(double delta)
    {
        _fpsLabel.Text = $"FPS: {Engine.GetFramesPerSecond()}";

        var mousePosition = _workArea.GetLocalMousePosition();
        var isInside = new Rect2(Vector2.Zero, _workArea.Size).HasPoint(mousePosition);
        _cursorLabel.Text = isInside
            ? $"Cursor: {(int)mousePosition.X}, {(int)mousePosition.Y}"
            : "Cursor: --";
    }

    private void BindTool(string nodePath, string displayName)
    {
        var button = GetNode<Button>(nodePath);
        button.Toggled += pressed =>
        {
            if (pressed)
            {
                _toolLabel.Text = displayName;
            }
        };
    }

    private void OnSavePressed()
    {
        // Saving belongs to the future Save System; keep the button as a visible stub.
        _statusLabel.Text = "Save is not implemented yet";
        GD.Print("Save requested: not implemented in Prototype 0.1");
    }
}
