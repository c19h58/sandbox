using Godot;
using SandBox.Core.Managers;

namespace SandBox.UI.MainMenu;

public partial class MainMenuScreen : Control
{
    public override void _Ready()
    {
        var router = GetNode<SceneRouter>("/root/SceneRouter");

        GetNode<Button>("%NewWorldButton").Pressed += router.StartNewWorld;
        GetNode<Button>("%SettingsButton").Pressed += () => router.OpenSettings(SceneRouter.MainMenuScene);
        GetNode<Button>("%ExitButton").Pressed += () => GetTree().Quit();
    }
}
