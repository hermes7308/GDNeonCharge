using Godot;
using System;

public partial class Portal : Area2D
{
    private double _rotTime = 0.0;
    private bool _active = true;

    public override void _Ready()
    {
        BodyEntered += _OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        _rotTime += delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        float radius = 24.0f;
        Color portalColor = new Color(0.7f, 0.2f, 1.0f);

        // 글로우
        DrawCircle(Vector2.Zero, radius + 4.0f, new Color(0.7f, 0.2f, 1.0f, 0.15f));
        // 메인 링
        DrawCircle(Vector2.Zero, radius, portalColor, false, 3.0f);

        // 내부 소용돌이
        int orbitCount = 4;
        for (int i = 0; i < orbitCount; i++)
        {
            double baseAngle = (double)i / orbitCount * 2.0 * Math.PI;
            double angle = baseAngle + _rotTime * 3.5;
            double dist = radius * 0.6 + Math.Sin(_rotTime * 5.0 + i) * 3.0;
            Vector2 pos = new Vector2((float)Math.Cos(angle) * (float)dist, (float)Math.Sin(angle) * (float)dist);

            DrawCircle(pos, 4.0f - i * 0.5f, portalColor);
        }

        // 코어
        float coreScale = 0.7f + (float)Math.Sin(_rotTime * 8.0) * 0.1f;
        DrawCircle(Vector2.Zero, radius * 0.3f * coreScale, new Color(1.0f, 1.0f, 1.0f, 0.9f));
    }

    private void _OnBodyEntered(Node2D body)
    {
        if (_active && body.Name.ToString() == "Player" && body is CharacterBody2D cb)
        {
            _active = false;
            _AnimatePlayerAbsorption(cb);
            GameManager.Instance.TriggerLevelClear();
        }
    }

    private void _AnimatePlayerAbsorption(CharacterBody2D player)
    {
        player.SetPhysicsProcess(false);

        var tween = CreateTween().SetParallel(true);
        tween.TweenProperty(player, "global_position", GlobalPosition, 0.8f)
            .SetTrans(Tween.TransitionType.Quint)
            .SetEase(Tween.EaseType.Out);
        tween.TweenProperty(player, "scale", Vector2.Zero, 0.8f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.In);

        _CreateClearParticles();
    }

    private void _CreateClearParticles()
    {
        var particles = new CpuParticles2D();
        particles.Position = GlobalPosition;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Amount = 30;
        particles.Lifetime = 1.0f;
        particles.Explosiveness = 0.9f;
        particles.Spread = 180.0f;
        particles.Gravity = Vector2.Zero;
        particles.InitialVelocityMin = 120.0f;
        particles.InitialVelocityMax = 240.0f;

        particles.Color = new Color(0.7f, 0.2f, 1.0f);
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 1.0f));
        curve.AddPoint(new Vector2(1.0f, 0.0f));
        particles.ScaleAmountCurve = curve;
        particles.ScaleAmountMin = 2.0f;
        particles.ScaleAmountMax = 5.0f;

        GetParent().AddChild(particles);

        var timer = GetTree().CreateTimer(1.2f);
        timer.Timeout += () => particles.QueueFree();
    }
}
