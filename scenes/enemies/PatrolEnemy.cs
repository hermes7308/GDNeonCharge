using Godot;
using System;

public partial class PatrolEnemy : EnemyBase
{
    [Export] public float Speed = 100.0f;

    private float _moveDirection = -1.0f;
    private float _rollRotation = 0.0f;
    private float _gravity = 980.0f;

    private RayCast2D _floorRay;
    private RayCast2D _wallRay;

    public override void _Ready()
    {
        base._Ready();
        _floorRay = GetNode<RayCast2D>("FloorRayCast");
        _wallRay = GetNode<RayCast2D>("WallRayCast");

        _floorRay.Enabled = true;
        _wallRay.Enabled = true;
    }

    protected override void _ProcessEnemy(double delta)
    {
        float fDelta = (float)delta;

        if (!IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y + _gravity * fDelta);
        }
        else
        {
            Velocity = new Vector2(Velocity.X, 0.0f);
        }

        bool shouldTurn = false;

        if (_wallRay.IsColliding())
        {
            shouldTurn = true;
        }

        if (IsOnFloor() && !_floorRay.IsColliding())
        {
            shouldTurn = true;
        }

        if (shouldTurn)
        {
            _moveDirection *= -1.0f;
            _wallRay.TargetPosition = new Vector2(_moveDirection * 22.0f, 0.0f);
            _floorRay.Position = new Vector2(_moveDirection * 16.0f, 0.0f);
        }

        Velocity = new Vector2(_moveDirection * Speed, Velocity.Y);
        MoveAndSlide();

        _rollRotation += (Velocity.X / 16.0f) * fDelta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        float radius = 16.0f;
        Color sawColor = new Color(1.0f, 0.3f, 0.2f);
        if (FlashTimer > 0.0f)
        {
            sawColor = new Color(1.0f, 1.0f, 1.0f);
        }

        DrawSetTransform(Vector2.Zero, _rollRotation, Vector2.One);

        // 중앙 구체
        DrawCircle(Vector2.Zero, radius * 0.5f, new Color(0.2f, 0.05f, 0.05f, 1.0f));
        DrawCircle(Vector2.Zero, radius * 0.4f, sawColor);

        // 톱니
        int teethCount = 8;
        float outerRadius = radius * 1.1f;
        float innerRadius = radius * 0.7f;

        for (int i = 0; i < teethCount; i++)
        {
            float angle1 = (float)i / teethCount * 2.0f * Mathf.Pi;
            float angle2 = ((float)i + 0.5f) / teethCount * 2.0f * Mathf.Pi;
            float angle3 = (float)(i + 1) / teethCount * 2.0f * Mathf.Pi;

            Vector2 p1 = new Vector2(Mathf.Cos(angle1) * innerRadius, Mathf.Sin(angle1) * innerRadius);
            Vector2 p2 = new Vector2(Mathf.Cos(angle2) * outerRadius, Mathf.Sin(angle2) * outerRadius);
            Vector2 p3 = new Vector2(Mathf.Cos(angle3) * innerRadius, Mathf.Sin(angle3) * innerRadius);

            DrawLine(p1, p2, sawColor, 2.0f);
            DrawLine(p2, p3, sawColor, 2.0f);
            DrawLine(p3, p1, sawColor, 1.5f);
        }

        DrawSetTransform(Vector2.Zero, 0, Vector2.One);
    }
}
