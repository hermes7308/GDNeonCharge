using Godot;
using System;

public partial class Spikes : Area2D
{
    [Export] public int Damage = 1;

    public override void _Ready()
    {
        BodyEntered += _OnBodyEntered;
    }

    public override void _Draw()
    {
        float halfW = 16.0f;
        float h = 16.0f;
        Color spikeColor = new Color(1.0f, 0.2f, 0.1f);

        Vector2[] points = {
            new Vector2(-halfW, 0), new Vector2(-halfW / 2.0f, -h), new Vector2(0, 0),
            new Vector2(0, 0), new Vector2(halfW / 2.0f, -h), new Vector2(halfW, 0)
        };

        // 글로우
        DrawPolyline(points, new Color(1.0f, 0.2f, 0.1f, 0.25f), 5.0f);
        // 가시
        DrawPolyline(points, spikeColor, 2.0f);
        // 밑받침
        DrawLine(new Vector2(-halfW, 0), new Vector2(halfW, 0), spikeColor, 1.5f);
    }

    private void _OnBodyEntered(Node2D body)
    {
        if (body.Name.ToString() == "Player")
        {
            if (body.HasMethod("take_damage"))
            {
                body.Call("take_damage", Damage, GlobalPosition);
            }
        }
    }
}
