using Godot;
using System;

public partial class ChasingEnemy : EnemyBase
{
    [Export] public float MaxSpeed = 160.0f;
    [Export] public float Acceleration = 300.0f;
    [Export] public float DetectionRange = 280.0f;

    private CharacterBody2D _targetPlayer = null;
    private double _hoverTime = 0.0;

    public override void _Ready()
    {
        base._Ready();
        var rand = new Random();
        _hoverTime = rand.NextDouble() * 10.0;
    }

    protected override void _ProcessEnemy(double delta)
    {
        float fDelta = (float)delta;

        if (_targetPlayer == null)
        {
            var players = GetTree().GetNodesInGroup("Player");
            if (players.Count > 0)
            {
                _targetPlayer = players[0] as CharacterBody2D;
            }
        }

        if (GodotObject.IsInstanceValid(_targetPlayer))
        {
            float distToPlayer = GlobalPosition.DistanceTo(_targetPlayer.GlobalPosition);

            if (distToPlayer <= DetectionRange)
            {
                Vector2 dir = (_targetPlayer.GlobalPosition - GlobalPosition).Normalized();
                Velocity = Velocity.MoveToward(dir * MaxSpeed, Acceleration * fDelta);
            }
            else
            {
                Velocity = Velocity.MoveToward(Vector2.Zero, Acceleration * 0.5f * fDelta);
                _ProcessHovering(fDelta);
            }
        }
        else
        {
            _targetPlayer = null;
            _ProcessHovering(fDelta);
        }

        MoveAndSlide();
        QueueRedraw();
    }

    private void _ProcessHovering(float delta)
    {
        _hoverTime += delta;
        Velocity = new Vector2(Velocity.X, (float)Math.Sin(_hoverTime * 4.0) * 12.0f);
    }

    public override void _Draw()
    {
        float radius = 14.0f;
        Color droneColor = new Color(1.0f, 0.4f, 0.2f);
        if (FlashTimer > 0.0f)
        {
            droneColor = new Color(1.0f, 1.0f, 1.0f);
        }

        float wingYOffset = (float)Math.Sin(_hoverTime * 20.0) * 4.0f;

        // 왼쪽 날개
        DrawLine(new Vector2(-radius, 0), new Vector2(-radius - 8.0f, wingYOffset), droneColor, 2.0f);
        DrawCircle(new Vector2(-radius - 8.0f, wingYOffset), 3.0f, new Color(0.2f, 0.2f, 0.2f));

        // 오른쪽 날개
        DrawLine(new Vector2(radius, 0), new Vector2(radius + 8.0f, -wingYOffset), droneColor, 2.0f);
        DrawCircle(new Vector2(radius + 8.0f, -wingYOffset), 3.0f, new Color(0.2f, 0.2f, 0.2f));

        // 중심 프레임
        DrawCircle(Vector2.Zero, radius, new Color(0.1f, 0.05f, 0.0f, 0.9f));
        DrawCircle(Vector2.Zero, radius - 2.0f, droneColor);

        // 눈
        Color eyeColor = new Color(1.0f, 0.0f, 0.0f);
        if (GodotObject.IsInstanceValid(_targetPlayer) && GlobalPosition.DistanceTo(_targetPlayer.GlobalPosition) <= DetectionRange)
        {
            eyeColor = new Color(1.0f, 0.2f + (float)Math.Abs(Math.Sin(_hoverTime * 10.0)) * 0.8f, 0.1f);
        }

        DrawCircle(Vector2.Zero, 5.0f, new Color(0.1f, 0.1f, 0.1f));
        DrawCircle(Vector2.Zero, 3.0f, eyeColor);
    }
}
