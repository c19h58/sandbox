using Godot;
using SandBox.Core.Managers;

namespace SandBox.UI.GameHUD;

/// <summary>
/// Pause overlay. For now it only controls UI state because there is no simulation yet.
/// </summary>
public partial class PauseMenu : Control
{
    private SceneRouter _router = null!;

    public override void _Ready()
    {
        // Keep handling input while the scene tree is paused.
        ProcessMode = ProcessModeEnum.Always;
        _router = GetNode<SceneRouter>("/root/SceneRouter");

        GetNode<Button>("%ResumeButton").Pressed += Close;
        GetNode<Button>("%PauseSettingsButton").Pressed +=
            () => _router.OpenSettings(SceneRouter.GameScene);
        GetNode<Button>("%PauseMainMenuButton").Pressed += _router.GoToMainMenu;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed("ui_cancel"))
        {
            return;
        }

        if (Visible)
        {
            Close();
        }
        else
        {
            Open();
        }

        GetViewport().SetInputAsHandled();
    }

    public void Open()
    {
        Visible = true;
        GetTree().Paused = true;
        GetNode<Button>("%ResumeButton").GrabFocus();
    }

    public void Close()
    {
        Visible = false;
        GetTree().Paused = false;
    }
}
