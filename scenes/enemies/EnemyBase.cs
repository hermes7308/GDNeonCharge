using Godot;
using System;

public partial class EnemyBase : CharacterBody2D
{
    [Export] public int MaxHealth = 2;
    [Export] public int Damage = 1;
    [Export] public int ScoreValue = 100;

    protected int Health = 0;
    protected bool IsDead = false;
    protected float FlashTimer = 0.0f;

    public override void _Ready()
    {
        Health = MaxHealth;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsDead)
            return;

        if (FlashTimer > 0.0f)
        {
            FlashTimer -= (float)delta;
            QueueRedraw();
        }

        _ProcessEnemy(delta);
        _CheckPlayerCollision();
    }

    protected virtual void _ProcessEnemy(double delta)
    {
    }

    private void _CheckPlayerCollision()
    {
        int collisionCount = GetSlideCollisionCount();
        for (int i = 0; i < collisionCount; i++)
        {
            KinematicCollision2D collision = GetSlideCollision(i);
            if (collision.GetCollider() is Player player)
            {
                player.take_damage(Damage, GlobalPosition);
            }
        }
    }

    public void take_damage(int amount)
    {
        if (IsDead)
            return;

        Health -= amount;
        FlashTimer = 0.15f;
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Hurt);

        if (Health <= 0)
        {
            Die();
        }
        else
        {
            _OnHit();
        }
    }

    protected virtual void _OnHit()
    {
    }

    public void Die()
    {
        IsDead = true;
        GameManager.Instance.AddScore(ScoreValue);
        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Explosion);
        _CreateExplosionEffect();
        QueueFree();
    }

    private void _CreateExplosionEffect()
    {
        var particles = new CpuParticles2D();
        particles.Position = GlobalPosition;
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Amount = 16;
        particles.Lifetime = 0.5f;
        particles.Explosiveness = 1.0f;
        particles.Spread = 180.0f;
        particles.Gravity = new Vector2(0, 100.0f);
        particles.InitialVelocityMin = 100.0f;
        particles.InitialVelocityMax = 220.0f;

        particles.Color = new Color(1.0f, 0.4f, 0.1f);
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 1.0f));
        curve.AddPoint(new Vector2(1.0f, 0.0f));
        particles.ScaleAmountCurve = curve;
        particles.ScaleAmountMin = 2.0f;
        particles.ScaleAmountMax = 5.0f;

        GetParent().AddChild(particles);

        var timer = GetTree().CreateTimer(0.6f);
        timer.Timeout += () => particles.QueueFree();
    }
}
