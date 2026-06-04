using Godot;
using System;

public partial class MainMenu : Control
{
    private Button _startButton;
    private Button _optionsButton;
    private Button _quitButton;
    private Label _highScoreLabel;

    public override void _Ready()
    {
        _startButton = GetNode<Button>("MarginContainer/HBoxContainer/MenuColumn/Buttons/StartButton");
        _optionsButton = GetNode<Button>("MarginContainer/HBoxContainer/MenuColumn/Buttons/OptionsButton");
        _quitButton = GetNode<Button>("MarginContainer/HBoxContainer/MenuColumn/Buttons/QuitButton");
        _highScoreLabel = GetNode<Label>("MarginContainer/HBoxContainer/MenuColumn/HighScoreLabel");

        if (_highScoreLabel != null)
        {
            _highScoreLabel.Text = $"HIGH SCORE: {SaveManager.Instance.HighScore:D6}";
        }

        SaveManager.Instance.ApplySettings();

        _startButton.Pressed += _OnStartPressed;
        _optionsButton.Pressed += _OnOptionsPressed;
        _quitButton.Pressed += _OnQuitPressed;

        _SetupButtonEffects(_startButton);
        _SetupButtonEffects(_optionsButton);
        _SetupButtonEffects(_quitButton);

        if (OS.HasFeature("web"))
        {
            _quitButton.Visible = false;
        }
    }

    private void _SetupButtonEffects(Button btn)
    {
        btn.MouseEntered += () =>
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
            var tween = CreateTween();
            tween.TweenProperty(btn, "custom_minimum_size", new Vector2(240, 52), 0.15f)
                .SetTrans(Tween.TransitionType.Quad)
                .SetEase(Tween.EaseType.Out);
        };

        btn.MouseExited += () =>
        {
            var tween = CreateTween();
            tween.TweenProperty(btn, "custom_minimum_size", new Vector2(220, 48), 0.15f)
                .SetTrans(Tween.TransitionType.Quad)
                .SetEase(Tween.EaseType.Out);
        };
    }

    private void _OnStartPressed()
    {
        GameManager.Instance.StartNewGame();
    }

    private void _OnOptionsPressed()
    {
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
        GetTree().ChangeSceneToFile("res://scenes/ui/options_menu.tscn");
    }

    private void _OnQuitPressed()
    {
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);

        SoundManager.Instance.StopAllAudio();

        var timer = GetTree().CreateTimer(0.1f);
        timer.Timeout += () => GetTree().Quit();
    }
}
