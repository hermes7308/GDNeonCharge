using Godot;
using System;

public partial class Hud : Control
{
    private Label _scoreLabel;
    private Label _batteryLabel;
    private Label _levelLabel;

    private int _currentHp = 5;
    private int _maxHp = 5;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("MarginContainer/VBoxContainer/TopRow/ScoreLabel");
        _batteryLabel = GetNode<Label>("MarginContainer/VBoxContainer/TopRow/BatteryLabel");
        _levelLabel = GetNode<Label>("MarginContainer/VBoxContainer/TopRow/LevelLabel");

        if (_levelLabel != null && GameManager.Instance != null)
        {
            _levelLabel.Text = $"STAGE {GameManager.Instance.CurrentLevelIdx + 1}";
        }

        GameManager.Instance.ScoreChanged += _OnScoreChanged;
        GameManager.Instance.HpChanged += _OnHpChanged;
        GameManager.Instance.BatteryChanged += _OnBatteryChanged;

        _OnScoreChanged(GameManager.Instance.CurrentScore);
        _OnHpChanged(GameManager.Instance.PlayerHp, GameManager.Instance.PlayerMaxHp);
        _OnBatteryChanged(GameManager.Instance.BatteryCount);
    }

    public override void _Draw()
    {
        Vector2 startPos = new Vector2(24, 60);
        float cellW = 16.0f;
        float cellH = 24.0f;
        float spacing = 6.0f;

        for (int i = 0; i < _maxHp; i++)
        {
            var cellRect = new Rect2(startPos.X + i * (cellW + spacing), startPos.Y, cellW, cellH);

            if (i < _currentHp)
            {
                Color hpColor = new Color(0.0f, 0.8f, 1.0f);
                if (_currentHp <= 1)
                {
                    hpColor = (Time.GetTicksMsec() / 150) % 2 == 0 ? new Color(1.0f, 0.2f, 0.2f) : new Color(0.4f, 0.1f, 0.1f);
                }

                DrawRect(cellRect, hpColor, true);
                DrawRect(cellRect, new Color(1.0f, 1.0f, 1.0f, 0.5f), false, 1.5f);
            }
            else
            {
                DrawRect(cellRect, new Color(0.1f, 0.1f, 0.1f, 0.6f), true);
                DrawRect(cellRect, new Color(0.3f, 0.3f, 0.3f, 0.4f), false, 1.0f);
            }
        }
    }

    private void _OnScoreChanged(int newScore)
    {
        if (_scoreLabel != null)
        {
            _scoreLabel.Text = $"SCORE: {newScore:D6}";
        }
    }

    private void _OnHpChanged(int newHp, int maxHpVal)
    {
        _currentHp = newHp;
        _maxHp = maxHpVal;
        QueueRedraw();
    }

    private void _OnBatteryChanged(int count)
    {
        if (_batteryLabel != null)
        {
            _batteryLabel.Text = $"ENERGY: {count}";
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && GameManager.Instance != null)
        {
            GameManager.Instance.ScoreChanged -= _OnScoreChanged;
            GameManager.Instance.HpChanged -= _OnHpChanged;
            GameManager.Instance.BatteryChanged -= _OnBatteryChanged;
        }
        base.Dispose(disposing);
    }
}
