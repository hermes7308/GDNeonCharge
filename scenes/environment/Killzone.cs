using Godot;
using System;

public partial class Killzone : Area2D
{
    public override void _Ready()
    {
        BodyEntered += _OnBodyEntered;
    }

    private void _OnBodyEntered(Node2D body)
    {
        if (body.Name.ToString() == "Player")
        {
            GameManager.Instance.DamagePlayer(99);
        }
    }
}
