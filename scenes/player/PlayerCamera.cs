using Godot;
using System;

public partial class PlayerCamera : Camera2D
{
    private float _shakeDuration = 0.0f;
    private float _shakeIntensity = 0.0f;
    private float _shakeTimer = 0.0f;

    private Vector2 _originalOffset = Vector2.Zero;
    private Random _rand = new();

    public override void _Ready()
    {
        GameManager.Instance.ScreenShakeRequested += TriggerShake;
        _originalOffset = Offset;
    }

    public override void _Process(double delta)
    {
        if (_shakeTimer > 0.0f)
        {
            _shakeTimer -= (float)delta;
            float currentIntensity = _shakeIntensity * (_shakeTimer / _shakeDuration);

            Offset = _originalOffset + new Vector2(
                (float)(_rand.NextDouble() * 2.0 - 1.0) * currentIntensity,
                (float)(_rand.NextDouble() * 2.0 - 1.0) * currentIntensity
            );

            if (_shakeTimer <= 0.0f)
            {
                Offset = _originalOffset;
            }
        }
        else
        {
            Offset = _originalOffset;
        }
    }

    public void TriggerShake(float duration, float intensity)
    {
        _shakeDuration = duration;
        _shakeIntensity = intensity;
        _shakeTimer = duration;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && GameManager.Instance != null)
        {
            GameManager.Instance.ScreenShakeRequested -= TriggerShake;
        }
        base.Dispose(disposing);
    }
}
