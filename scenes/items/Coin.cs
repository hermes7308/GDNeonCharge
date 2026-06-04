using Godot;
using System;

public partial class Coin : Area2D
{
    [Export] public int ScoreValue = 100;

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
        Position = new Vector2(Position.X, _originalY + (float)Math.Sin(_hoverTime * 3.0) * 6.0f);
        QueueRedraw();
    }

    public override void _Draw()
    {
        float rotScale = (float)Math.Cos(_hoverTime * 4.0);
        float radius = 10.0f;

        DrawSetTransform(Vector2.Zero, 0.0f, new Vector2(rotScale, 1.0f));

        DrawCircle(Vector2.Zero, radius, new Color(1.0f, 0.8f, 0.2f, 0.3f));
        DrawCircle(Vector2.Zero, radius - 2.0f, new Color(1.0f, 0.9f, 0.0f, 0.9f));
        DrawCircle(Vector2.Zero, radius - 4.0f, new Color(0.8f, 0.5f, 0.0f, 1.0f));
        DrawCircle(Vector2.Zero, radius * 0.25f, new Color(1.0f, 0.9f, 0.2f));

        DrawSetTransform(Vector2.Zero, 0.0f, Vector2.One);
    }

    private void _OnBodyEntered(Node2D body)
    {
        if (body.Name.ToString() == "Player")
        {
            _CreateCollectParticles();
            GameManager.Instance.AddScore(ScoreValue);
            QueueFree();
        }
    }

    private void _CreateCollectParticles()
    {
        var particles = new CpuParticles2D();
        particles.Position = GlobalPosition;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Amount = 10;
        particles.Lifetime = 0.4f;
        particles.Explosiveness = 1.0f;
        particles.Spread = 180.0f;
        particles.Gravity = Vector2.Zero;
        particles.InitialVelocityMin = 80.0f;
        particles.InitialVelocityMax = 140.0f;

        particles.Color = new Color(1.0f, 0.8f, 0.2f);
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 1.0f));
        curve.AddPoint(new Vector2(1.0f, 0.0f));
        particles.ScaleAmountCurve = curve;
        particles.ScaleAmountMin = 1.5f;
        particles.ScaleAmountMax = 3.0f;

        GetParent().AddChild(particles);

        var timer = GetTree().CreateTimer(0.5f);
        timer.Timeout += () => particles.QueueFree();
    }
}
