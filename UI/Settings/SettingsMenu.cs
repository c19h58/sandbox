using System.Collections.Generic;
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

    private readonly List<Vector2I> _availableSizes = new(WindowSizes);
    private GameSettings _settings = null!;
    private OptionButton _resolutionOption = null!;
    private CheckBox _fullscreenCheck = null!;
    private HSlider _volumeSlider = null!;
    private Label _volumeValue = null!;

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

        SetupResolution();
        SetupFullscreen();
        SetupVolume();

        GetNode<Button>("%BackButton").Pressed += router.CloseSettings;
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
        var currentSize = DisplayServer.WindowGetSize();
        if (!_availableSizes.Contains(currentSize))
        {
            _availableSizes.Add(currentSize);
        }

        var selectedIndex = 0;
        for (var i = 0; i < _availableSizes.Count; i++)
        {
            var size = _availableSizes[i];
            _resolutionOption.AddItem($"{size.X} x {size.Y}", i);

            if (size == currentSize)
            {
                selectedIndex = i;
            }
        }

        _resolutionOption.Selected = selectedIndex;
        _resolutionOption.ItemSelected += OnResolutionSelected;
    }

    private void OnResolutionSelected(long index)
    {
        var size = _availableSizes[(int)index];

        // Leave fullscreen first, otherwise the window size change is not visible.
        if (DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Fullscreen)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        }

        DisplayServer.WindowSetSize(size);

        var screen = DisplayServer.ScreenGetSize(DisplayServer.WindowGetCurrentScreen());
        DisplayServer.WindowSetPosition((screen - size) / 2);
    }

    private void SetupFullscreen()
    {
        _fullscreenCheck.ButtonPressed =
            DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Fullscreen;
        _fullscreenCheck.Toggled += OnFullscreenToggled;
    }

    private void OnFullscreenToggled(bool enabled)
    {
        DisplayServer.WindowSetMode(
            enabled ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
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
