using Godot;

[GlobalClass]
public partial class PlayerStats : Resource
{
    [ExportGroup("Movement")]
    [Export] public float Speed { get; set; } = 300.0f;
    [Export] public float Acceleration { get; set; } = 1200.0f;
    [Export] public float Friction { get; set; } = 1000.0f;

    [ExportGroup("Jump")]
    [Export] public float JumpVelocity { get; set; } = -550.0f;
    [Export] public float GravityScale { get; set; } = 1.6f;
    [Export] public float DoubleJumpVelocity { get; set; } = -450.0f;

    [ExportGroup("Wall Movement")]
    [Export] public float WallSlideSpeed { get; set; } = 120.0f;
    [Export] public float WallJumpPush { get; set; } = 400.0f;
    [Export] public float WallJumpUp { get; set; } = -500.0f;

    [ExportGroup("Dash")]
    [Export] public float DashSpeed { get; set; } = 750.0f;
    [Export] public float DashDuration { get; set; } = 0.15f;
    [Export] public float DashCooldown { get; set; } = 0.8f;

    [ExportGroup("Combat")]
    [Export] public float ShootCooldown { get; set; } = 0.3f;
    [Export] public float BulletSpeed { get; set; } = 800.0f;
    [Export] public int BulletDamage { get; set; } = 1;
}
