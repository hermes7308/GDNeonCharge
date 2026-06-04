using Godot;
using System;

public partial class OptionsMenu : Control
{
    private HSlider _masterSlider;
    private HSlider _bgmSlider;
    private HSlider _sfxSlider;
    private CheckBox _fullscreenCheckbox;
    private Button _backButton;
    private Button _resetButton;

    public override void _Ready()
    {
        _masterSlider = GetNode<HSlider>("MarginContainer/VBoxContainer/SettingsGrid/MasterSlider");
        _bgmSlider = GetNode<HSlider>("MarginContainer/VBoxContainer/SettingsGrid/BGMSlider");
        _sfxSlider = GetNode<HSlider>("MarginContainer/VBoxContainer/SettingsGrid/SFXSlider");
        _fullscreenCheckbox = GetNode<CheckBox>("MarginContainer/VBoxContainer/SettingsGrid/FullscreenCheckbox");
        _backButton = GetNode<Button>("MarginContainer/VBoxContainer/Buttons/BackButton");
        _resetButton = GetNode<Button>("MarginContainer/VBoxContainer/Buttons/ResetButton");

        _masterSlider.Value = SaveManager.Instance.MasterVolume;
        _bgmSlider.Value = SaveManager.Instance.BgmVolume;
        _sfxSlider.Value = SaveManager.Instance.SfxVolume;
        _fullscreenCheckbox.ButtonPressed = SaveManager.Instance.Fullscreen;

        _masterSlider.ValueChanged += _OnMasterChanged;
        _bgmSlider.ValueChanged += _OnBgmChanged;
        _sfxSlider.ValueChanged += _OnSfxChanged;
        _fullscreenCheckbox.Toggled += _OnFullscreenToggled;

        _backButton.Pressed += _OnBackPressed;
        _resetButton.Pressed += _OnResetPressed;

        _SetupButtonEffects(_backButton);
        _SetupButtonEffects(_resetButton);
    }

    private void _SetupButtonEffects(Button btn)
    {
        btn.MouseEntered += () => SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
    }

    private void _OnMasterChanged(double value)
    {
        SaveManager.Instance.MasterVolume = (float)value;
        SaveManager.Instance.ApplySettings();
        SaveManager.Instance.SaveGame();
    }

    private void _OnBgmChanged(double value)
    {
        SaveManager.Instance.BgmVolume = (float)value;
        SaveManager.Instance.ApplySettings();
        SaveManager.Instance.SaveGame();
    }

    private void _OnSfxChanged(double value)
    {
        SaveManager.Instance.SfxVolume = (float)value;
        SaveManager.Instance.ApplySettings();
        SaveManager.Instance.SaveGame();
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
    }

    private void _OnFullscreenToggled(bool toggled)
    {
        SaveManager.Instance.Fullscreen = toggled;
        SaveManager.Instance.ApplySettings();
        SaveManager.Instance.SaveGame();
    }

    private void _OnResetPressed()
    {
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Explosion);

        SaveManager.Instance.HighScore = 0;
        SaveManager.Instance.UnlockedLevels = 1;
        SaveManager.Instance.MasterVolume = 0.8f;
        SaveManager.Instance.BgmVolume = 0.8f;
        SaveManager.Instance.SfxVolume = 0.8f;
        SaveManager.Instance.Fullscreen = false;

        SaveManager.Instance.SaveGame();
        SaveManager.Instance.ApplySettings();

        _masterSlider.Value = 0.8;
        _bgmSlider.Value = 0.8;
        _sfxSlider.Value = 0.8;
        _fullscreenCheckbox.ButtonPressed = false;
    }

    private void _OnBackPressed()
    {
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
        GetTree().ChangeSceneToFile("res://scenes/ui/main_menu.tscn");
    }
}
