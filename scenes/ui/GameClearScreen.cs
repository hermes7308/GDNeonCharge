using Godot;
using System;

public partial class GameClearScreen : Control
{
    private Label _scoreLabel;
    private Button _nextButton;
    private Button _menuButton;
    private Label _congratLabel;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("CenterContainer/VBoxContainer/ScoreLabel");
        _nextButton = GetNode<Button>("CenterContainer/VBoxContainer/Buttons/NextButton");
        _menuButton = GetNode<Button>("CenterContainer/VBoxContainer/Buttons/MenuButton");
        _congratLabel = GetNode<Label>("CenterContainer/VBoxContainer/CongratLabel");

        if (_scoreLabel != null)
        {
            _scoreLabel.Text = $"ACQUIRED SCORE: {GameManager.Instance.CurrentScore:D6}";
        }

        bool hasNextLevel = GameManager.Instance.CurrentLevelIdx + 1 < GameManager.Instance.Levels.Length;

        if (_nextButton != null)
        {
            if (hasNextLevel)
            {
                _nextButton.Visible = true;
                _nextButton.Text = "NEXT MISSION";
            }
            else
            {
                _nextButton.Visible = false;
                if (_congratLabel != null)
                {
                    _congratLabel.Text = "★ SYSTEM COMPLETED ★\nALL LEVELES ARE CLEARED!";
                    _congratLabel.Visible = true;
                }
            }
        }

        if (_nextButton != null)
        {
            _nextButton.Pressed += _OnNextPressed;
        }
        _menuButton.Pressed += _OnMenuPressed;

        if (_nextButton != null)
        {
            _SetupButtonEffects(_nextButton);
        }
        _SetupButtonEffects(_menuButton);
    }

    private void _SetupButtonEffects(Button btn)
    {
        btn.MouseEntered += () => SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
    }

    private void _OnNextPressed()
    {
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
        GameManager.Instance.LoadNextLevel();
    }

    private void _OnMenuPressed()
    {
        GameManager.Instance.LoadMainMenu();
    }
}
