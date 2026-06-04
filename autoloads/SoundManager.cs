using Godot;
using System;
using System.Collections.Generic;

public partial class SoundManager : Node
{
    public static SoundManager Instance { get; private set; }

    public enum SfxType
    {
        Jump,
        Coin,
        Shoot,
        Explosion,
        Hurt,
        Powerup,
        Click
    }

    private Dictionary<SfxType, AudioStreamWav> _sfxCache = new();
    private AudioStreamPlayer _bgmPlayer;
    private AudioStreamGeneratorPlayback _bgmGenerator;
    private double _bgmTime = 0.0;
    private double _bgmTempo = 120.0;
    private double _bgmBeatDuration;

    private static readonly Dictionary<string, float> Notes = new()
    {
        { "C4", 261.63f }, { "D4", 293.66f }, { "E4", 329.63f }, { "G4", 392.00f }, { "A4", 440.00f },
        { "C5", 523.25f }, { "D5", 587.33f }, { "E5", 659.25f }, { "G5", 783.99f }, { "A5", 880.00f },
        { "REST", 0.0f }
    };

    private static readonly string[] Melody = {
        "A4", "C5", "E5", "A5", "E5", "C5", "G4", "B4",
        "D5", "G5", "D5", "B4", "F4", "A4", "C5", "F5",
        "C5", "A4", "E4", "G4", "B4", "E5", "B4", "G4"
    };

    private static readonly string[] BassLine = {
        "A3", "A3", "G3", "G3", "F3", "F3", "E3", "E3"
    };

    private static readonly Dictionary<string, float> NotesBass = new()
    {
        { "A3", 110.00f }, { "G3", 98.00f }, { "F3", 87.31f }, { "E3", 82.41f }
    };

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        _bgmBeatDuration = 60.0 / _bgmTempo;
        _InitializeAudioBuses();
        _PrecacheSfx();
        _StartChiptuneBgm();
    }

    private void _InitializeAudioBuses()
    {
        // BGM 버스 추가
        var bgmBusIdx = AudioServer.GetBusIndex("BGM");
        if (bgmBusIdx == -1)
        {
            AudioServer.AddBus();
            bgmBusIdx = AudioServer.GetBusCount() - 1;
            AudioServer.SetBusName(bgmBusIdx, "BGM");
            AudioServer.SetBusSend(bgmBusIdx, "Master");
        }

        // SFX 버스 추가
        var sfxBusIdx = AudioServer.GetBusIndex("SFX");
        if (sfxBusIdx == -1)
        {
            AudioServer.AddBus();
            sfxBusIdx = AudioServer.GetBusCount() - 1;
            AudioServer.SetBusName(sfxBusIdx, "SFX");
            AudioServer.SetBusSend(sfxBusIdx, "Master");
        }
    }

    private void _PrecacheSfx()
    {
        _sfxCache[SfxType.Jump] = _SynthesizeJump();
        _sfxCache[SfxType.Coin] = _SynthesizeCoin();
        _sfxCache[SfxType.Shoot] = _SynthesizeShoot();
        _sfxCache[SfxType.Explosion] = _SynthesizeExplosion();
        _sfxCache[SfxType.Hurt] = _SynthesizeHurt();
        _sfxCache[SfxType.Powerup] = _SynthesizePowerup();
        _sfxCache[SfxType.Click] = _SynthesizeClick();
    }

    public void PlaySfx(SfxType type)
    {
        if (!_sfxCache.TryGetValue(type, out var stream))
            return;

        var player = new AudioStreamPlayer();
        player.Stream = stream;
        player.Bus = "SFX";
        AddChild(player);
        player.Play();
        player.Finished += () => player.QueueFree();
    }

    private AudioStreamWav _SynthesizeJump()
    {
        var stream = new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format8Bits,
            MixRate = 22050,
            Stereo = false
        };

        double duration = 0.12;
        int numSamples = (int)(duration * stream.MixRate);
        byte[] data = new byte[numSamples];

        double phase = 0.0;
        for (int i = 0; i < numSamples; i++)
        {
            double t = (double)i / stream.MixRate;
            double freq = 180.0 + (t / duration) * 450.0;
            phase += (2.0 * Math.PI * freq) / stream.MixRate;
            double val = Math.Sin(phase);
            double env = 1.0 - (t / duration);
            val *= env;

            data[i] = (byte)((val + 1.0) * 127.0);
        }

        stream.Data = data;
        return stream;
    }

    private AudioStreamWav _SynthesizeCoin()
    {
        var stream = new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format8Bits,
            MixRate = 22050,
            Stereo = false
        };

        double duration = 0.25;
        int numSamples = (int)(duration * stream.MixRate);
        byte[] data = new byte[numSamples];

        double phase = 0.0;
        for (int i = 0; i < numSamples; i++)
        {
            double t = (double)i / stream.MixRate;
            double freq = 987.77; // B5
            if (t > 0.06)
                freq = 1318.51; // E6

            phase += (2.0 * Math.PI * freq) / stream.MixRate;
            double val = Math.Sin(phase);
            val = val * 0.8 + Math.Sin(phase * 2.0) * 0.2;
            double env = Math.Exp(-8.0 * t);
            val *= env;

            data[i] = (byte)((val + 1.0) * 127.0);
        }

        stream.Data = data;
        return stream;
    }

    private AudioStreamWav _SynthesizeShoot()
    {
        var stream = new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format8Bits,
            MixRate = 22050,
            Stereo = false
        };

        double duration = 0.15;
        int numSamples = (int)(duration * stream.MixRate);
        byte[] data = new byte[numSamples];

        double phase = 0.0;
        for (int i = 0; i < numSamples; i++)
        {
            double t = (double)i / stream.MixRate;
            double freq = 800.0 - (t / duration) * 600.0;
            phase += (2.0 * Math.PI * freq) / stream.MixRate;
            double val = Math.Sin(phase) > 0.0 ? 1.0 : -1.0;
            double env = 1.0 - (t / duration);
            val *= env * 0.4;

            data[i] = (byte)((val + 1.0) * 127.0);
        }

        stream.Data = data;
        return stream;
    }

    private AudioStreamWav _SynthesizeExplosion()
    {
        var stream = new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format8Bits,
            MixRate = 11025,
            Stereo = false
        };

        double duration = 0.4;
        int numSamples = (int)(duration * stream.MixRate);
        byte[] data = new byte[numSamples];

        var rand = new Random();
        double noiseVal = 0.0;
        for (int i = 0; i < numSamples; i++)
        {
            double t = (double)i / stream.MixRate;
            double r = rand.NextDouble() * 2.0 - 1.0;
            noiseVal = noiseVal * 0.85 + r * 0.15;
            double env = 1.0 - (t / duration);
            double val = noiseVal * env;

            data[i] = (byte)((val + 1.0) * 127.0);
        }

        stream.Data = data;
        return stream;
    }

    private AudioStreamWav _SynthesizeHurt()
    {
        var stream = new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format8Bits,
            MixRate = 22050,
            Stereo = false
        };

        double duration = 0.18;
        int numSamples = (int)(duration * stream.MixRate);
        byte[] data = new byte[numSamples];

        var rand = new Random();
        double phase = 0.0;
        for (int i = 0; i < numSamples; i++)
        {
            double t = (double)i / stream.MixRate;
            double freq = 300.0 - (t / duration) * 200.0;
            phase += (2.0 * Math.PI * freq) / stream.MixRate;
            double val = Math.Sin(phase);
            val = val * 0.7 + (rand.NextDouble() * 0.6 - 0.3);
            double env = Math.Exp(-6.0 * t);
            val *= env * 0.8;

            data[i] = (byte)((val + 1.0) * 127.0);
        }

        stream.Data = data;
        return stream;
    }

    private AudioStreamWav _SynthesizePowerup()
    {
        var stream = new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format8Bits,
            MixRate = 22050,
            Stereo = false
        };

        double duration = 0.35;
        int numSamples = (int)(duration * stream.MixRate);
        byte[] data = new byte[numSamples];

        double phase = 0.0;
        for (int i = 0; i < numSamples; i++)
        {
            double t = (double)i / stream.MixRate;
            float freq = Notes["C4"];
            if (t > 0.08) freq = Notes["E4"];
            if (t > 0.16) freq = Notes["G4"];
            if (t > 0.24) freq = Notes["C5"];

            phase += (2.0 * Math.PI * freq) / stream.MixRate;
            double val = Math.Sin(phase);
            double env = 1.0 - (t / duration);
            val *= env * 0.7;

            data[i] = (byte)((val + 1.0) * 127.0);
        }

        stream.Data = data;
        return stream;
    }

    private AudioStreamWav _SynthesizeClick()
    {
        var stream = new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format8Bits,
            MixRate = 22050,
            Stereo = false
        };

        double duration = 0.04;
        int numSamples = (int)(duration * stream.MixRate);
        byte[] data = new byte[numSamples];

        double phase = 0.0;
        for (int i = 0; i < numSamples; i++)
        {
            double t = (double)i / stream.MixRate;
            double freq = 1200.0 - (t / duration) * 800.0;
            phase += (2.0 * Math.PI * freq) / stream.MixRate;
            double val = Math.Sin(phase);
            double env = 1.0 - (t / duration);
            val *= env * 0.5;

            data[i] = (byte)((val + 1.0) * 127.0);
        }

        stream.Data = data;
        return stream;
    }

    private void _StartChiptuneBgm()
    {
        _bgmPlayer = new AudioStreamPlayer();
        var generator = new AudioStreamGenerator
        {
            MixRate = 22050,
            BufferLength = 0.1f
        };
        _bgmPlayer.Stream = generator;
        _bgmPlayer.Bus = "BGM";
        AddChild(_bgmPlayer);
        _bgmPlayer.Play();

        _bgmGenerator = _bgmPlayer.GetStreamPlayback() as AudioStreamGeneratorPlayback;
    }

    public override void _Process(double delta)
    {
        if (_bgmGenerator == null)
            return;

        int framesAvailable = _bgmGenerator.GetFramesAvailable();
        if (framesAvailable > 0)
        {
            _FillBgmBuffer(framesAvailable);
        }
    }

    private void _FillBgmBuffer(int frames)
    {
        double sampleRate = 22050.0;
        Vector2[] buffer = new Vector2[frames];

        for (int i = 0; i < frames; i++)
        {
            double beatTime = _bgmTime % _bgmBeatDuration;
            double beatProgress = beatTime / _bgmBeatDuration;

            int totalBeats = (int)(_bgmTime / _bgmBeatDuration * 2.0); // 8분음표 개수
            int melodyIdx = totalBeats % Melody.Length;
            int bassIdx = (totalBeats / 4) % BassLine.Length;

            string melodyNote = Melody[melodyIdx];
            string bassNote = BassLine[bassIdx];

            float freqM = Notes.TryGetValue(melodyNote, out var valM) ? valM : 0.0f;
            float freqB = NotesBass.TryGetValue(bassNote, out var valB) ? valB : 0.0f;

            double valMelody = 0.0;
            if (freqM > 0.0f)
            {
                double phaseM = 2.0 * Math.PI * freqM * _bgmTime;
                double phMod = phaseM % (2.0 * Math.PI);
                valMelody = Math.Abs(phMod - Math.PI) * 2.0 / Math.PI - 1.0;

                double noteEnv = 1.0 - ((_bgmTime * 2.0) % _bgmBeatDuration / _bgmBeatDuration);
                noteEnv = Math.Clamp(noteEnv * 1.5, 0.0, 1.0);
                valMelody *= noteEnv * 0.12;
            }

            double valBass = 0.0;
            if (freqB > 0.0f)
            {
                double phaseB = 2.0 * Math.PI * freqB * _bgmTime;
                valBass = Math.Sin(phaseB) * 0.7 + Math.Sin(phaseB * 2.0) * 0.3;
                double bassEnv = 1.0 - ((_bgmTime / 2.0) % _bgmBeatDuration / _bgmBeatDuration);
                valBass *= Math.Clamp(bassEnv * 2.0, 0.0, 1.0) * 0.15;
            }

            float finalVal = (float)(valMelody + valBass);
            buffer[i] = new Vector2(finalVal, finalVal);

            _bgmTime += 1.0 / sampleRate;
        }

        _bgmGenerator.PushBuffer(buffer);
    }

    public void SetBgmPaused(bool paused)
    {
        if (_bgmPlayer != null)
        {
            _bgmPlayer.StreamPaused = paused;
        }
    }

    public void StopAllAudio()
    {
        _bgmGenerator = null;
        if (_bgmPlayer != null)
        {
            _bgmPlayer.Stop();
            _bgmPlayer.QueueFree();
        }
        foreach (Node child in GetChildren())
        {
            if (child is AudioStreamPlayer player)
            {
                player.Stop();
                player.QueueFree();
            }
        }
    }
}
