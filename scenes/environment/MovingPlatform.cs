using Godot;
using System;

public partial class MovingPlatform : Path2D
{
    [Export] public float Speed = 120.0f;
    [Export] public bool Loop = false;

    private float _direction = 1.0f;
    private PathFollow2D _pathFollow;
    private AnimatableBody2D _platformBody;

    public override void _Ready()
    {
        _pathFollow = GetNode<PathFollow2D>("PathFollow2D");
        _platformBody = GetNode<AnimatableBody2D>("PlatformBody");

        if (_pathFollow != null)
        {
            _pathFollow.Loop = Loop;
            _pathFollow.Rotates = false;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_pathFollow == null || Curve == null || _platformBody == null)
            return;

        float pathLength = Curve.GetBakedLength();
        if (pathLength <= 0.0f)
            return;

        float fDelta = (float)delta;

        if (Loop)
        {
            _pathFollow.Progress += Speed * fDelta;
        }
        else
        {
            float nextProgress = _pathFollow.Progress + Speed * _direction * fDelta;

            if (nextProgress >= pathLength)
            {
                nextProgress = pathLength;
                _direction = -1.0f;
            }
            else if (nextProgress <= 0.0f)
            {
                nextProgress = 0.0f;
                _direction = 1.0f;
            }

            _pathFollow.Progress = nextProgress;
        }

        _platformBody.GlobalPosition = _pathFollow.GlobalPosition;
    }
}
