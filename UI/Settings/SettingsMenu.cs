using Godot;
using SandBox.Core.Managers;

namespace SandBox.UI.Settings;

public partial class SettingsMenu : Control
{
    private static readonly Vector2I[] WindowSizes =
    {
        new(1280, 720),
        new(1920, 1080),
        new(2560, 1440),
    };

    private GameSettings _settings = null!;
    private OptionButton _resolutionOption = null!;
    private CheckBox _fullscreenCheck = null!;
    private HSlider _volumeSlider = null!;
    private Label _volumeValue = null!;
    private Label _displayStatus = null!;

    public override void _Ready()
    {
        // Settings can be opened while the game tree is paused, so it must keep processing.
        ProcessMode = ProcessModeEnum.Always;

        var router = GetNode<SceneRouter>("/root/SceneRouter");
        _settings = GetNode<GameSettings>("/root/GameSettings");

        _resolutionOption = GetNode<OptionButton>("%ResolutionOption");
        _fullscreenCheck = GetNode<CheckBox>("%FullscreenCheck");
        _volumeSlider = GetNode<HSlider>("%VolumeSlider");
        _volumeValue = GetNode<Label>("%VolumeValue");
        _displayStatus = GetNode<Label>("%DisplayStatus");

        SetupResolution();
        SetupFullscreen();
        SetupVolume();

        GetNode<Button>("%BackButton").Pressed += router.CloseSettings;
    }

    public override void _Process(double delta)
    {
        // The window can also leave fullscreen through the OS window controls.
        var isFullscreen = IsFullscreen();
        if (_fullscreenCheck.ButtonPressed != isFullscreen)
        {
            _fullscreenCheck.SetPressedNoSignal(isFullscreen);
        }

        var windowSize = DisplayServer.WindowGetSize();
        _displayStatus.Text = isFullscreen
            ? $"Current: {windowSize.X} x {windowSize.Y} - Fullscreen"
            : $"Current: {windowSize.X} x {windowSize.Y} - Windowed";
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed("ui_cancel"))
        {
            return;
        }

        GetNode<SceneRouter>("/root/SceneRouter").CloseSettings();
        GetViewport().SetInputAsHandled();
    }

    private void SetupResolution()
    {
        foreach (var size in WindowSizes)
        {
            _resolutionOption.AddItem($"{size.X} x {size.Y}");
        }

        // In fullscreen the window reports the desktop size, so use the stored choice instead.
        var referenceSize = IsFullscreen() ? _settings.WindowedSize : DisplayServer.WindowGetSize();
        var selectedIndex = FindClosestResolutionIndex(referenceSize);
        _resolutionOption.Select(selectedIndex);

        if (!IsFullscreen())
        {
            _settings.WindowedSize = WindowSizes[selectedIndex];
        }

        _resolutionOption.ItemSelected += OnResolutionSelected;
    }

    private void OnResolutionSelected(long index)
    {
        var size = WindowSizes[(int)index];
        _settings.WindowedSize = size;

        // A window size can only be applied in windowed mode.
        if (IsFullscreen())
        {
            _fullscreenCheck.SetPressedNoSignal(false);
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        }

        ApplyWindowedSize(size);
    }

    private void SetupFullscreen()
    {
        _fullscreenCheck.SetPressedNoSignal(IsFullscreen());
        _fullscreenCheck.Toggled += OnFullscreenToggled;
    }

    private void OnFullscreenToggled(bool enabled)
    {
        if (enabled)
        {
            // Remember the selected windowed resolution before the OS resizes the window.
            _settings.WindowedSize = WindowSizes[Mathf.Max(_resolutionOption.Selected, 0)];
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
            return;
        }

        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        ApplyWindowedSize(_settings.WindowedSize);
    }

    private static bool IsFullscreen()
    {
        var mode = DisplayServer.WindowGetMode();
        return mode is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen;
    }

    private static void ApplyWindowedSize(Vector2I size)
    {
        DisplayServer.WindowSetSize(size);

        var screen = DisplayServer.ScreenGetSize(DisplayServer.WindowGetCurrentScreen());
        var maxX = Mathf.Max(0, screen.X - size.X);
        var maxY = Mathf.Max(0, screen.Y - size.Y);
        var centeredX = Mathf.Clamp((screen.X - size.X) / 2, 0, maxX);
        var centeredY = Mathf.Clamp((screen.Y - size.Y) / 2, 0, maxY);

        DisplayServer.WindowSetPosition(new Vector2I(centeredX, centeredY));
    }

    private static int FindClosestResolutionIndex(Vector2I size)
    {
        var bestIndex = 0;
        var bestDistance = long.MaxValue;

        for (var i = 0; i < WindowSizes.Length; i++)
        {
            var delta = WindowSizes[i] - size;
            var distance = (long)delta.X * delta.X + (long)delta.Y * delta.Y;

            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    private void SetupVolume()
    {
        var percent = Mathf.RoundToInt(_settings.MasterVolume * 100f);
        _volumeSlider.Value = percent;
        UpdateVolumeLabel(percent);
        _volumeSlider.ValueChanged += OnVolumeChanged;
    }

    private void OnVolumeChanged(double value)
    {
        _settings.MasterVolume = (float)value / 100f;
        UpdateVolumeLabel((int)value);
    }

    private void UpdateVolumeLabel(int percent) => _volumeValue.Text = $"{percent}%";
}
