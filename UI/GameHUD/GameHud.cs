using System.Collections.Generic;
using Godot;
using SandBox.Core.Managers;
using SandBox.Modules.Elements;
using SandBox.World;

namespace SandBox.UI.GameHUD;

/// <summary>
/// Connects the game screen widgets with the current world state.
/// Contains UI logic only; simulation lives outside the HUD.
/// </summary>
public partial class GameHud : Control
{
    private readonly List<ElementDefinition> _elementDefinitions = new();

    private WorldController _world = null!;
    private WorldCanvas _workArea = null!;
    private Button _brushButton = null!;
    private Label _fpsLabel = null!;
    private Label _cursorLabel = null!;
    private Label _statusLabel = null!;
    private Label _toolLabel = null!;

    public override void _Ready()
    {
        _world = GetNode<WorldController>("World");
        _workArea = GetNode<WorldCanvas>("%WorkArea");
        _fpsLabel = GetNode<Label>("%FpsLabel");
        _cursorLabel = GetNode<Label>("%CursorLabel");
        _statusLabel = GetNode<Label>("%StatusLabel");
        _toolLabel = GetNode<Label>("%ToolName");
        _brushButton = GetNode<Button>("%BrushButton");

        _workArea.Bind(_world);

        GetNode<Label>("%WorldTitle").Text = _world.WorldName;
        GetNode<Label>("%WorldSizeLabel").Text = $"World: {_world.Width} x {_world.Height}";

        var router = GetNode<SceneRouter>("/root/SceneRouter");
        var pauseMenu = GetNode<PauseMenu>("%PauseMenu");

        GetNode<Button>("%PauseButton").Pressed += pauseMenu.Open;
        GetNode<Button>("%SettingsButton").Pressed += () => router.OpenSettings(SceneRouter.GameScene);
        GetNode<Button>("%SaveButton").Pressed += OnSavePressed;

        SetupTools();
        SetupElementList();
    }

    public override void _Process(double delta)
    {
        _fpsLabel.Text = $"FPS: {Engine.GetFramesPerSecond()}";

        var mousePosition = _workArea.GetLocalMousePosition();
        _cursorLabel.Text = _workArea.TryGetCell(mousePosition, out var cell)
            ? $"Cell: {cell.X}, {cell.Y}"
            : "Cell: --";
    }

    private void SetupElementList()
    {
        var categorySelect = GetNode<OptionButton>("%CategorySelect");
        categorySelect.AddItem("All");
        categorySelect.Selected = 0;

        var elementList = GetNode<ItemList>("%ElementList");
        elementList.Clear();
        elementList.FixedIconSize = new Vector2I(24, 24);

        foreach (var definition in _world.Modules.Elements)
        {
            var icon = ResourceLoader.Load<Texture2D>(definition.IconPath);
            var index = elementList.AddItem(definition.Name, icon, selectable: !definition.IsPlaceholder);
            elementList.SetItemTooltip(index, definition.Description);
            _elementDefinitions.Add(definition);
        }

        elementList.ItemSelected += OnElementSelected;

        if (_elementDefinitions.Count > 0)
        {
            elementList.Select(0);
            SelectElement(0);
        }
    }

    private void OnElementSelected(long index)
    {
        if (index < 0 || index >= _elementDefinitions.Count)
        {
            return;
        }

        SelectElement((int)index);
    }

    private void SelectElement(int index)
    {
        var definition = _elementDefinitions[index];
        _workArea.ActiveElement = definition.Type;
        _workArea.ActiveTool = CanvasTool.Brush;
        _brushButton.ButtonPressed = true;
        _statusLabel.Text = $"{definition.Name} selected";
    }

    private void SetupTools()
    {
        BindTool("%CursorButton", "Cursor", CanvasTool.None);
        BindTool("%BrushButton", "Brush", CanvasTool.Brush);
        BindTool("%EraserButton", "Eraser", CanvasTool.Eraser);
        BindTool("%MoveButton", "Move", CanvasTool.None);
    }

    private void BindTool(string nodePath, string displayName, CanvasTool tool)
    {
        var button = GetNode<Button>(nodePath);
        button.Toggled += pressed =>
        {
            if (!pressed)
            {
                return;
            }

            _workArea.ActiveTool = tool;
            _toolLabel.Text = displayName;
        };
    }

    private void OnSavePressed()
    {
        // Saving belongs to the future Save System; keep the button as a visible stub.
        _statusLabel.Text = "Save is not implemented yet";
        GD.Print("Save requested: not implemented in Prototype 0.2");
    }
}
