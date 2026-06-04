using Godot;
using System;

public partial class GameOverScreen : Control
{
    private Label _scoreLabel;
    private Button _retryButton;
    private Button _menuButton;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("CenterContainer/VBoxContainer/ScoreLabel");
        _retryButton = GetNode<Button>("CenterContainer/VBoxContainer/Buttons/RetryButton");
        _menuButton = GetNode<Button>("CenterContainer/VBoxContainer/Buttons/MenuButton");

        if (_scoreLabel != null)
        {
            _scoreLabel.Text = $"FINAL SCORE: {GameManager.Instance.CurrentScore:D6}";
        }

        _retryButton.Pressed += _OnRetryPressed;
        _menuButton.Pressed += _OnMenuPressed;

        _SetupButtonEffects(_retryButton);
        _SetupButtonEffects(_menuButton);
    }

    private void _SetupButtonEffects(Button btn)
    {
        btn.MouseEntered += () => SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
    }

    private void _OnRetryPressed()
    {
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
        GameManager.Instance.PlayerHp = GameManager.Instance.PlayerMaxHp;
        GetTree().ChangeSceneToFile(GameManager.Instance.Levels[GameManager.Instance.CurrentLevelIdx]);
    }

    private void _OnMenuPressed()
    {
        GameManager.Instance.LoadMainMenu();
    }
}
