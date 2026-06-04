using Godot;
using System;

public partial class PauseMenu : Control
{
    private Button _resumeButton;
    private Button _restartButton;
    private Button _menuButton;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Visible = false;

        _resumeButton = GetNode<Button>("CenterContainer/VBoxContainer/Buttons/ResumeButton");
        _restartButton = GetNode<Button>("CenterContainer/VBoxContainer/Buttons/RestartButton");
        _menuButton = GetNode<Button>("CenterContainer/VBoxContainer/Buttons/MenuButton");

        _resumeButton.Pressed += TogglePause;
        _restartButton.Pressed += _OnRestartPressed;
        _menuButton.Pressed += _OnMenuPressed;

        _SetupButtonEffects(_resumeButton);
        _SetupButtonEffects(_restartButton);
        _SetupButtonEffects(_menuButton);
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("pause"))
        {
            string currentScene = GetTree().CurrentScene.Name.ToString();
            if (currentScene != "MainMenu" && currentScene != "GameOverScreen" && currentScene != "GameClearScreen")
            {
                TogglePause();
            }
        }
    }

    private void _SetupButtonEffects(Button btn)
    {
        btn.MouseEntered += () => SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
    }

    public void TogglePause()
    {
        bool newPauseState = !GetTree().Paused;
        GetTree().Paused = newPauseState;
        Visible = newPauseState;

        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
    }

    private void _OnRestartPressed()
    {
        GetTree().Paused = false;
        Visible = false;
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);

        GameManager.Instance.PlayerHp = GameManager.Instance.PlayerMaxHp;
        GetTree().ReloadCurrentScene();
    }

    private void _OnMenuPressed()
    {
        GetTree().Paused = false;
        Visible = false;
        GameManager.Instance.LoadMainMenu();
    }
}
