using Godot;
using System;

public partial class Bullet : Area2D
{
    public float Speed = 800.0f;
    public int Damage = 1;
    public Vector2 Direction = Vector2.Right;

    public override void _Ready()
    {
        // 2초 후 자동 소멸
        var timer = GetTree().CreateTimer(2.0f);
        timer.Timeout += () => QueueFree();

        BodyEntered += _OnBodyEntered;
        AreaEntered += _OnAreaEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Direction * Speed * (float)delta;
    }

    public override void _Draw()
    {
        float length = 16.0f;
        float thickness = 4.0f;

        // 네온 글로우
        DrawLine(new Vector2(-length / 2.0f, 0), new Vector2(length / 2.0f, 0), new Color(1.0f, 0.2f, 0.6f, 0.4f), thickness * 2.5f);
        // 내부 코어
        DrawLine(new Vector2(-length / 2.0f, 0), new Vector2(length / 2.0f, 0), new Color(1.0f, 1.0f, 1.0f, 1.0f), thickness);
    }

    private void _OnBodyEntered(Node2D body)
    {
#pragma warning disable CS0618 // TileMap is obsolete in Godot 4.3+
        if (body is TileMap || body is TileMapLayer || body is StaticBody2D || body.Name.ToString().StartsWith("Ground") || body.Name.ToString().StartsWith("Gate"))
#pragma warning restore CS0618
        {
            _CreateImpactEffect();
            QueueFree();
        }
        else if (body.HasMethod("take_damage"))
        {
            body.Call("take_damage", Damage);
            _CreateImpactEffect();
            QueueFree();
        }
    }

    private void _OnAreaEntered(Area2D area)
    {
        if (area.HasMethod("take_damage"))
        {
            area.Call("take_damage", Damage);
            _CreateImpactEffect();
            QueueFree();
        }
    }

    private void _CreateImpactEffect()
    {
        var particles = new CpuParticles2D();
        particles.Position = GlobalPosition;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Amount = 12;
        particles.Lifetime = 0.3f;
        particles.Explosiveness = 1.0f;
        particles.Spread = 180.0f;
        particles.Gravity = Vector2.Zero;
        particles.InitialVelocityMin = 100.0f;
        particles.InitialVelocityMax = 200.0f;

        particles.Color = new Color(1.0f, 0.2f, 0.6f);
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 1.0f));
        curve.AddPoint(new Vector2(1.0f, 0.0f));
        particles.ScaleAmountCurve = curve;
        particles.ScaleAmountMin = 2.0f;
        particles.ScaleAmountMax = 4.0f;

        GetParent().AddChild(particles);

        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Click);

        var timer = GetTree().CreateTimer(0.4f);
        timer.Timeout += () => particles.QueueFree();
    }
}
