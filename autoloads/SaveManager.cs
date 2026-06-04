using Godot;
using System;

public partial class SaveManager : Node
{
    public static SaveManager Instance { get; private set; }

    private const string SavePath = "user://save_data.cfg";

    public float MasterVolume = 0.8f;
    public float BgmVolume = 0.8f;
    public float SfxVolume = 0.8f;
    public bool Fullscreen = false;
    public int HighScore = 0;
    public int UnlockedLevels = 1;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        LoadGame();
    }

    public void SaveGame()
    {
        var config = new ConfigFile();

        config.SetValue("audio", "master", MasterVolume);
        config.SetValue("audio", "bgm", BgmVolume);
        config.SetValue("audio", "sfx", SfxVolume);
        config.SetValue("display", "fullscreen", Fullscreen);
        config.SetValue("game", "high_score", HighScore);
        config.SetValue("game", "unlocked_levels", UnlockedLevels);

        Error err = config.Save(SavePath);
        if (err != Error.Ok)
        {
            GD.PushError($"게임 저장 실패! 에러 코드: {err}");
        }
    }

    public void LoadGame()
    {
        var config = new ConfigFile();
        Error err = config.Load(SavePath);

        if (err == Error.Ok)
        {
            MasterVolume = (float)config.GetValue("audio", "master", 0.8f);
            BgmVolume = (float)config.GetValue("audio", "bgm", 0.8f);
            SfxVolume = (float)config.GetValue("audio", "sfx", 0.8f);
            Fullscreen = (bool)config.GetValue("display", "fullscreen", false);
            HighScore = (int)config.GetValue("game", "high_score", 0);
            UnlockedLevels = (int)config.GetValue("game", "unlocked_levels", 1);

            ApplySettings();
        }
        else
        {
            SaveGame();
        }
    }

    public void ApplySettings()
    {
        _SetBusVolume("Master", MasterVolume);
        _SetBusVolume("BGM", BgmVolume);
        _SetBusVolume("SFX", SfxVolume);

        if (Fullscreen)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
        }
        else
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        }
    }

    private void _SetBusVolume(string busName, float volumeRatio)
    {
        int busIdx = AudioServer.GetBusIndex(busName);
        if (busIdx == -1 && busName != "Master")
        {
            AudioServer.AddBus();
            busIdx = AudioServer.GetBusCount() - 1;
            AudioServer.SetBusName(busIdx, busName);
            AudioServer.SetBusSend(busIdx, "Master");
        }

        if (busIdx != -1)
        {
            // linear_to_db와 동일한 기능: Mathf.LinearToDb()
            float db = Mathf.LinearToDb(volumeRatio);
            AudioServer.SetBusVolumeDb(busIdx, db);
            AudioServer.SetBusMute(busIdx, volumeRatio <= 0.01f);
        }
    }

    public bool UpdateHighScore(int newScore)
    {
        if (newScore > HighScore)
        {
            HighScore = newScore;
            SaveGame();
            return true;
        }
        return false;
    }
}
