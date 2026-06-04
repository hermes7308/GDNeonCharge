using Godot;
using System;

public partial class Battery : Area2D
{
    private double _hoverTime = 0.0;
    private float _originalY = 0.0f;

    public override void _Ready()
    {
        _originalY = Position.Y;
        BodyEntered += _OnBodyEntered;
        var rand = new Random();
        _hoverTime = rand.NextDouble() * 5.0;
    }

    public override void _PhysicsProcess(double delta)
    {
        _hoverTime += delta;
        Position = new Vector2(Position.X, _originalY + (float)Math.Sin(_hoverTime * 2.5) * 5.0f);
        QueueRedraw();
    }

    public override void _Draw()
    {
        float w = 12.0f;
        float h = 18.0f;
        Color batColor = new Color(0.2f, 1.0f, 0.4f);

        // 글로우
        DrawRect(new Rect2(-w / 2.0f, -h / 2.0f, w, h), new Color(0.2f, 1.0f, 0.4f, 0.25f), false, 4.0f);
        // 메인 프레임
        DrawRect(new Rect2(-w / 2.0f, -h / 2.0f, w, h), batColor, false, 2.0f);
        // 상단 캡
        DrawRect(new Rect2(-3.0f, -h / 2.0f - 3.0f, 6.0f, 3.0f), batColor, true);

        // 내부 충전 전력
        float fillPct = 0.4f + (float)Math.Abs(Math.Sin(_hoverTime * 4.0)) * 0.5f;
        float fillH = (h - 6.0f) * fillPct;
        float fillY = h / 2.0f - 3.0f - fillH;

        DrawRect(new Rect2(-w / 2.0f + 3.0f, fillY, w - 6.0f, fillH), batColor, true);
    }

    private void _OnBodyEntered(Node2D body)
    {
        if (body.Name.ToString() == "Player")
        {
            GameManager.Instance.AddBattery(1);
            _CreateHealParticles();
            QueueFree();
        }
    }

    private void _CreateHealParticles()
    {
        var particles = new CpuParticles2D();
        particles.Position = GlobalPosition;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Amount = 12;
        particles.Lifetime = 0.5f;
        particles.Explosiveness = 0.8f;
        particles.Spread = 180.0f;
        particles.Gravity = new Vector2(0, -60.0f);
        particles.InitialVelocityMin = 40.0f;
        particles.InitialVelocityMax = 80.0f;

        particles.Color = new Color(0.2f, 1.0f, 0.4f);
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 1.0f));
        curve.AddPoint(new Vector2(1.0f, 0.0f));
        particles.ScaleAmountCurve = curve;
        particles.ScaleAmountMin = 2.0f;
        particles.ScaleAmountMax = 4.0f;

        GetParent().AddChild(particles);

        var timer = GetTree().CreateTimer(0.6f);
        timer.Timeout += () => particles.QueueFree();
    }
}
