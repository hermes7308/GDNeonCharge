using Godot;
using System;

public partial class Switch : Area2D
{
    [Signal] public delegate void ActivatedEventHandler();

    [Export] public bool OneShot = true;

    private bool _isActivated = false;

    public override void _Ready()
    {
        BodyEntered += _OnBodyEntered;
        AreaEntered += _OnAreaEntered;
    }

    public override void _Draw()
    {
        float w = 24.0f;
        float h = 8.0f;

        Color activeColor = _isActivated ? new Color(0.2f, 1.0f, 0.4f) : new Color(1.0f, 0.2f, 0.2f);

        // 스위치 베이스
        DrawRect(new Rect2(-w / 2.0f, -h / 2.0f, w, h), new Color(0.2f, 0.2f, 0.2f), true);
        DrawRect(new Rect2(-w / 2.0f, -h / 2.0f, w, h), activeColor, false, 1.5f);

        // 버튼 돔
        float btnH = _isActivated ? 3.0f : 6.0f;
        DrawRect(new Rect2(-w / 3.0f, -h / 2.0f - btnH, w * 2.0f / 3.0f, btnH), activeColor, true);

        // 글로우
        DrawRect(new Rect2(-w / 3.0f, -h / 2.0f - btnH, w * 2.0f / 3.0f, btnH), new Color(activeColor.R, activeColor.G, activeColor.B, 0.2f), false, 3.0f);
    }

    public void TriggerActivate()
    {
        if (_isActivated && OneShot)
            return;

        _isActivated = true;
        QueueRedraw();

        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Powerup);
        _CreateActivationParticles();

        EmitSignal(SignalName.Activated);
    }

    private void _OnBodyEntered(Node2D body)
    {
        if (body.Name.ToString() == "Player")
        {
            TriggerActivate();
        }
    }

    private void _OnAreaEntered(Area2D area)
    {
        if (area.Name.ToString().StartsWith("Bullet"))
        {
            TriggerActivate();
        }
    }

    private void _CreateActivationParticles()
    {
        var particles = new CpuParticles2D();
        particles.Position = GlobalPosition - new Vector2(0, 4);
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Amount = 8;
        particles.Lifetime = 0.3f;
        particles.Explosiveness = 1.0f;
        particles.Spread = 120.0f;
        particles.Direction = new Vector2(0, -1);
        particles.Gravity = new Vector2(0, 100.0f);
        particles.InitialVelocityMin = 60.0f;
        particles.InitialVelocityMax = 120.0f;

        particles.Color = new Color(0.2f, 1.0f, 0.4f);
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 1.0f));
        curve.AddPoint(new Vector2(1.0f, 0.0f));
        particles.ScaleAmountCurve = curve;

        GetParent().AddChild(particles);

        var timer = GetTree().CreateTimer(0.4f);
        timer.Timeout += () => particles.QueueFree();
    }
}
