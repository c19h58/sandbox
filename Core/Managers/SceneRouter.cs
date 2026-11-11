using Godot;

namespace SandBox.Core.Managers;

/// <summary>
/// Central navigation point for top-level screens.
/// Remembers where the settings screen was opened from so it can return there.
/// </summary>
public partial class SceneRouter : Node
{
    public const string MainMenuScene = "res://Scenes/MainMenu.tscn";
    public const string GameScene = "res://Scenes/Game.tscn";
    public const string SettingsScene = "res://Scenes/Settings.tscn";

    private string _settingsReturnScene = MainMenuScene;

    public void StartNewWorld() => ChangeScene(GameScene);

    public void GoToMainMenu() => ChangeScene(MainMenuScene);

    public void OpenSettings(string returnScene)
    {
        _settingsReturnScene = returnScene;
        ChangeScene(SettingsScene);
    }

    public void CloseSettings() => ChangeScene(_settingsReturnScene);

    private void ChangeScene(string scenePath)
    {
        // Every screen starts unpaused. The pause menu is an internal UI state of the game screen.
        GetTree().Paused = false;

        var error = GetTree().ChangeSceneToFile(scenePath);
        if (error != Error.Ok)
        {
            GD.PushError($"Failed to change scene to '{scenePath}': {error}");
        }
    }
}
