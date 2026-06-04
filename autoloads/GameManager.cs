using Godot;
using System;
using System.Collections.Generic;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    [Signal] public delegate void ScoreChangedEventHandler(int newScore);
    [Signal] public delegate void HpChangedEventHandler(int newHp, int maxHp);
    [Signal] public delegate void BatteryChangedEventHandler(int count);
    [Signal] public delegate void LevelClearedEventHandler();
    [Signal] public delegate void GameOverEventHandler();
    [Signal] public delegate void ScreenShakeRequestedEventHandler(float duration, float intensity);

    public string[] Levels = {
        "res://scenes/levels/level_01.tscn",
        "res://scenes/levels/level_02.tscn",
        "res://scenes/levels/level_03.tscn",
        "res://scenes/levels/level_04.tscn"
    };

    public int CurrentLevelIdx = 0;
    public int CurrentScore = 0;
    public int BatteryCount = 0;

    public int PlayerMaxHp = 5;
    public int PlayerHp = 5;
    public Vector2 CheckpointPosition = Vector2.Zero;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        _InitializeInputMap();
    }

    private void _InitializeInputMap()
    {
        var inputs = new Dictionary<string, Key[]>()
        {
            { "move_left", new[] { Key.A, Key.Left } },
            { "move_right", new[] { Key.D, Key.Right } },
            { "jump", new[] { Key.Space, Key.W, Key.Up } },
            { "dash", new[] { Key.Shift } },
            { "shoot", new[] { Key.J } },
            { "pause", new[] { Key.Escape } }
        };

        foreach (var pair in inputs)
        {
            string action = pair.Key;
            if (!InputMap.HasAction(action))
            {
                InputMap.AddAction(action);
            }
            foreach (Key key in pair.Value)
            {
                var ev = new InputEventKey();
                ev.PhysicalKeycode = key;
                InputMap.ActionAddEvent(action, ev);
            }
        }

        // shoot 액션에 마우스 클릭 이벤트 바인딩
        var evMb = new InputEventMouseButton();
        evMb.ButtonIndex = MouseButton.Left;
        InputMap.ActionAddEvent("shoot", evMb);
    }

    public void StartNewGame()
    {
        CurrentScore = 0;
        BatteryCount = 3;
        PlayerHp = PlayerMaxHp;
        CheckpointPosition = Vector2.Zero;
        CurrentLevelIdx = 0;

        GetTree().ChangeSceneToFile(Levels[CurrentLevelIdx]);
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
    }

    public void AddScore(int amount)
    {
        CurrentScore += amount;
        EmitSignal(SignalName.ScoreChanged, CurrentScore);
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Coin);
    }

    public void AddBattery(int amount)
    {
        BatteryCount += amount;
        EmitSignal(SignalName.BatteryChanged, BatteryCount);
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Powerup);

        HealPlayer(1);
    }

    public void HealPlayer(int amount)
    {
        PlayerHp = Math.Min(PlayerHp + amount, PlayerMaxHp);
        EmitSignal(SignalName.HpChanged, PlayerHp, PlayerMaxHp);
    }

    public void DamagePlayer(int amount, Vector2 knockbackSourcePos = default)
    {
        PlayerHp -= amount;
        EmitSignal(SignalName.HpChanged, PlayerHp, PlayerMaxHp);

        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Hurt);
        EmitSignal(SignalName.ScreenShakeRequested, 0.2f, 8.0f);
        TriggerFrameFreeze(0.05f, 0.1f);

        if (PlayerHp <= 0)
        {
            var players = GetTree().GetNodesInGroup("Player");
            if (players.Count > 0)
            {
                var player = players[0];
                if (player.HasMethod("die"))
                {
                    player.Call("die");
                }
                else if (player is CharacterBody2D cb)
                {
                    cb.SetPhysicsProcess(false);
                }
            }
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        BatteryCount -= 1;
        EmitSignal(SignalName.BatteryChanged, BatteryCount);

        EmitSignal(SignalName.GameOver);
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Explosion);

        if (BatteryCount <= 0)
        {
            GD.PrintRich("[color=red][b][SYSTEM] NO ENERGY LEFT! Returning to Main Menu.[/b][/color]");
            var timer = GetTree().CreateTimer(1.5f);
            timer.Timeout += () => LoadMainMenu();
        }
        else
        {
            GD.PrintRich($"[color=red][b][SYSTEM] PLAYER DIED.[/b][/color] Energy: {BatteryCount}. Respawning at checkpoint: {CheckpointPosition}");
            var timer = GetTree().CreateTimer(0.8f);
            timer.Timeout += () => RespawnPlayer();
        }
    }

    public void RespawnPlayer()
    {
        PlayerHp = PlayerMaxHp;
        EmitSignal(SignalName.HpChanged, PlayerHp, PlayerMaxHp);

        var players = GetTree().GetNodesInGroup("Player");
        if (players.Count > 0)
        {
            var player = players[0] as CharacterBody2D;
            if (player != null)
            {
                if (CheckpointPosition != Vector2.Zero)
                {
                    player.GlobalPosition = CheckpointPosition;
                }
                player.Velocity = Vector2.Zero;
                player.Scale = Vector2.One;
                player.SetPhysicsProcess(true);
                player.Visible = true;

                if (player.HasMethod("_create_dust_particles"))
                {
                    player.Call("_create_dust_particles", 12, new Color(0.2f, 0.8f, 1.0f));
                }
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.Powerup);
                GD.PrintRich("[color=orange][b][SYSTEM] PLAYER RESPAWNED.[/b][/color] Controls restored.");
            }
        }
    }

    public void SetCheckpoint(Vector2 pos)
    {
        CheckpointPosition = pos;
    }

    public void TriggerLevelClear()
    {
        EmitSignal(SignalName.LevelCleared);
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Powerup);
        GD.PrintRich("[color=cyan][b][SYSTEM] LEVEL CLEAR TRIGGERED![/b][/color] Current score: " + CurrentScore);

        SaveManager.Instance.UpdateHighScore(CurrentScore);

        if (CurrentLevelIdx + 2 > SaveManager.Instance.UnlockedLevels)
        {
            SaveManager.Instance.UnlockedLevels = CurrentLevelIdx + 2;
            SaveManager.Instance.SaveGame();
        }

        var timer = GetTree().CreateTimer(1.2f);
        timer.Timeout += () =>
        {
            CurrentLevelIdx += 1;
            if (CurrentLevelIdx < Levels.Length)
            {
                GD.PrintRich($"[color=green][b][SYSTEM] LOADING NEXT LEVEL:[/b][/color] Index: {CurrentLevelIdx} -> {Levels[CurrentLevelIdx]}");
                PlayerHp = PlayerMaxHp;
                CheckpointPosition = Vector2.Zero;
                GetTree().ChangeSceneToFile(Levels[CurrentLevelIdx]);
            }
            else
            {
                GD.PrintRich("[color=yellow][b][SYSTEM] ALL STAGES CLEARED![/b][/color] Loading GameClearScreen.");
                GetTree().ChangeSceneToFile("res://scenes/ui/game_clear_screen.tscn");
            }
        };
    }

    public void LoadNextLevel()
    {
        CurrentLevelIdx += 1;
        if (CurrentLevelIdx < Levels.Length)
        {
            PlayerHp = PlayerMaxHp;
            CheckpointPosition = Vector2.Zero;
            GetTree().ChangeSceneToFile(Levels[CurrentLevelIdx]);
        }
        else
        {
            GetTree().ChangeSceneToFile("res://scenes/ui/main_menu.tscn");
        }
    }

    public void LoadMainMenu()
    {
        GetTree().ChangeSceneToFile("res://scenes/ui/main_menu.tscn");
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);
    }

    public void TriggerFrameFreeze(float timeScale, float duration)
    {
        Engine.TimeScale = timeScale;
        var timer = GetTree().CreateTimer(duration * timeScale);
        timer.Timeout += () => Engine.TimeScale = 1.0f;
    }
}
