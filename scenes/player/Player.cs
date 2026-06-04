using Godot;
using System;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
    [Export] public PlayerStats Stats { get; set; }

    private PackedScene _bulletScene = GD.Load<PackedScene>("res://scenes/player/bullet.tscn");

    private float _gravity = 980.0f;
    private bool _doubleJumpAvailable = true;
    private bool _isDashing = false;
    private float _dashTimer = 0.0f;
    private float _dashCooldownTimer = 0.0f;
    private Vector2 _dashDir = Vector2.Zero;

    private float _shootCooldownTimer = 0.0f;
    private float _invincibilityTimer = 0.0f;
    private bool _isInvincible = false;
    private Vector2 _knockbackVelocity = Vector2.Zero;
    private float _knockbackTimer = 0.0f;

    private float _facingDirection = 1.0f;
    private Vector2 _bodyScale = Vector2.One;

    private struct TrailStep
    {
        public Vector2 Pos;
        public Vector2 Scale;
        public float Alpha;
    }
    private List<TrailStep> _dashTrail = new();

    public override void _Ready()
    {
        AddToGroup("Player");

        if (Stats == null)
        {
            Stats = GD.Load<PlayerStats>("res://resources/default_stats.tres");
            if (Stats == null)
            {
                Stats = new PlayerStats();
            }
        }

        if (GameManager.Instance.CheckpointPosition != Vector2.Zero)
        {
            GlobalPosition = GameManager.Instance.CheckpointPosition;
        }
        else
        {
            GameManager.Instance.CheckpointPosition = GlobalPosition;
        }

        GameManager.Instance.PlayerHp = GameManager.Instance.PlayerMaxHp;
        GameManager.Instance.EmitSignal(GameManager.SignalName.HpChanged, GameManager.Instance.PlayerHp, GameManager.Instance.PlayerMaxHp);
    }

    public override void _PhysicsProcess(double delta)
    {
        float fDelta = (float)delta;
        _UpdateTimers(fDelta);

        if (_isDashing)
        {
            _ProcessDash(fDelta);
            MoveAndSlide();
            QueueRedraw();
            return;
        }

        if (_knockbackTimer > 0.0f)
        {
            Velocity = _knockbackVelocity;
            _knockbackVelocity = _knockbackVelocity.MoveToward(Vector2.Zero, Stats.Friction * fDelta);
            Velocity = new Vector2(Velocity.X, Velocity.Y + _gravity * Stats.GravityScale * fDelta);
            MoveAndSlide();
            QueueRedraw();
            return;
        }

        if (!IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y + _gravity * Stats.GravityScale * fDelta);

            if (IsOnWall() && Velocity.Y > 0.0f && (Input.IsActionPressed("move_left") || Input.IsActionPressed("move_right")))
            {
                Velocity = new Vector2(Velocity.X, Math.Min(Velocity.Y, Stats.WallSlideSpeed));
                _doubleJumpAvailable = true;
            }
        }
        else
        {
            _doubleJumpAvailable = true;
        }

        float inputDir = Input.GetAxis("move_left", "move_right");
        if (inputDir != 0.0f)
        {
            Velocity = new Vector2(Mathf.MoveToward(Velocity.X, inputDir * Stats.Speed, Stats.Acceleration * fDelta), Velocity.Y);
            _facingDirection = inputDir;
        }
        else
        {
            Velocity = new Vector2(Mathf.MoveToward(Velocity.X, 0.0f, Stats.Friction * fDelta), Velocity.Y);
        }

        if (Input.IsActionJustPressed("jump"))
        {
            _HandleJump();
        }

        if (Input.IsActionJustPressed("dash") && _dashCooldownTimer <= 0.0f)
        {
            _StartDash(inputDir);
        }

        if (Input.IsActionPressed("shoot") && _shootCooldownTimer <= 0.0f)
        {
            _Shoot();
        }

        MoveAndSlide();

        _bodyScale = _bodyScale.MoveToward(Vector2.One, 5.0f * fDelta);
        QueueRedraw();
    }

    private void _UpdateTimers(float delta)
    {
        if (_shootCooldownTimer > 0.0f) _shootCooldownTimer -= delta;
        if (_dashCooldownTimer > 0.0f) _dashCooldownTimer -= delta;
        if (_knockbackTimer > 0.0f) _knockbackTimer -= delta;

        if (_invincibilityTimer > 0.0f)
        {
            _invincibilityTimer -= delta;
            Visible = ((int)(_invincibilityTimer * 10.0f) % 2 == 0);
        }
        else
        {
            if (_isInvincible)
            {
                _isInvincible = false;
                Visible = true;
            }
        }
    }

    private void _HandleJump()
    {
        if (IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, Stats.JumpVelocity);
            _bodyScale = new Vector2(0.7f, 1.3f);
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Jump);
            _CreateDustParticles(6, new Color(1.0f, 1.0f, 1.0f, 0.4f));
        }
        else if (IsOnWall() && !IsOnFloor())
        {
            Vector2 wallNormal = GetWallNormal();
            Velocity = new Vector2(wallNormal.X * Stats.WallJumpPush, Stats.WallJumpUp);
            _facingDirection = wallNormal.X;
            _bodyScale = new Vector2(0.8f, 1.2f);
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Jump);
            _CreateDustParticles(6, new Color(1.0f, 1.0f, 1.0f, 0.4f));
        }
        else if (_doubleJumpAvailable)
        {
            Velocity = new Vector2(Velocity.X, Stats.DoubleJumpVelocity);
            _doubleJumpAvailable = false;
            _bodyScale = new Vector2(1.2f, 0.8f);
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Jump);
            _CreateDustParticles(8, new Color(0.2f, 0.8f, 1.0f, 0.8f));
        }
    }

    private void _StartDash(float inputDir)
    {
        _isDashing = true;
        _dashTimer = Stats.DashDuration;
        _dashCooldownTimer = Stats.DashCooldown;

        if (inputDir != 0.0f)
        {
            _dashDir = new Vector2(inputDir, 0.0f).Normalized();
        }
        else
        {
            float yDir = 0.0f;
            if (Input.IsActionPressed("jump")) yDir = -1.0f;
            _dashDir = new Vector2(_facingDirection, yDir).Normalized();
        }

        Velocity = _dashDir * Stats.DashSpeed;
        _bodyScale = _dashDir.X != 0.0f ? new Vector2(1.5f, 0.6f) : new Vector2(0.6f, 1.5f);

        _isInvincible = true;
        _invincibilityTimer = Stats.DashDuration + 0.15f;

        _dashTrail.Clear();

        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Shoot);
        _CreateDustParticles(12, new Color(1.0f, 1.0f, 1.0f, 0.8f));
    }

    private void _ProcessDash(float delta)
    {
        _dashTimer -= delta;

        _dashTrail.Add(new TrailStep
        {
            Pos = GlobalPosition,
            Scale = _bodyScale,
            Alpha = 0.6f
        });

        if (_dashTrail.Count > 8)
        {
            _dashTrail.RemoveAt(0);
        }

        if (_dashTimer <= 0.0f)
        {
            _isDashing = false;
            Velocity = new Vector2(Math.Clamp(Velocity.X, -Stats.Speed, Stats.Speed), Velocity.Y);
        }
    }

    private void _Shoot()
    {
        _shootCooldownTimer = Stats.ShootCooldown;

        Vector2 mousePos = GetGlobalMousePosition();
        Vector2 shootDir = (mousePos - GlobalPosition).Normalized();

        var bullet = _bulletScene.Instantiate<Bullet>();
        bullet.GlobalPosition = GlobalPosition + shootDir * 18.0f;
        bullet.Direction = shootDir;
        bullet.Speed = Stats.BulletSpeed;
        bullet.Damage = Stats.BulletDamage;
        bullet.Rotation = shootDir.Angle();

        GetParent().AddChild(bullet);

        Velocity -= shootDir * 80.0f;
        _bodyScale = new Vector2(0.9f, 1.1f);

        SoundManager.Instance.PlaySfx(SoundManager.SfxType.Shoot);
    }

    public void take_damage(int amount, Vector2 sourcePos = default)
    {
        if (_isInvincible || _isDashing)
            return;

        _isInvincible = true;
        _invincibilityTimer = 1.0f;

        GameManager.Instance.DamagePlayer(amount, sourcePos);

        if (sourcePos != Vector2.Zero)
        {
            Vector2 dir = (GlobalPosition - sourcePos).Normalized();
            dir.Y = -0.5f;
            dir = dir.Normalized();
            _knockbackVelocity = dir * 450.0f;
            _knockbackTimer = 0.25f;
            Velocity = _knockbackVelocity;
        }

        _bodyScale = new Vector2(1.3f, 0.7f);
    }

    public void die()
    {
        _isDashing = false;
        Velocity = Vector2.Zero;
        SetPhysicsProcess(false);

        var tween = CreateTween().SetParallel(true);
        tween.TweenProperty(this, "scale", Vector2.Zero, 0.6f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.In);
        tween.TweenProperty(this, "rotation", Rotation + Mathf.Pi * 4.0f, 0.6f);
    }

    public override void _Draw()
    {
        float radius = 16.0f;

        // 1. 대시 잔상
        if (_isDashing || _dashTrail.Count > 0)
        {
            for (int i = 0; i < _dashTrail.Count; i++)
            {
                var trail = _dashTrail[i];
                Vector2 localPos = ToLocal(trail.Pos);
                float opacity = trail.Alpha * ((float)i / _dashTrail.Count);
                Color color = new Color(0.2f, 0.7f, 1.0f, opacity * 0.3f);

                DrawSetTransform(localPos, 0, trail.Scale);
                DrawCircle(Vector2.Zero, radius, color);
            }
            DrawSetTransform(Vector2.Zero, 0, Vector2.One);
        }

        // 2. 플레이어 본체
        DrawSetTransform(Vector2.Zero, 0, _bodyScale);

        DrawCircle(Vector2.Zero, radius, new Color(0.1f, 0.6f, 1.0f, 0.3f));
        DrawCircle(Vector2.Zero, radius - 2.0f, new Color(0.0f, 0.8f, 1.0f, 0.8f));
        DrawCircle(Vector2.Zero, radius - 4.0f, new Color(0.05f, 0.1f, 0.2f, 1.0f));

        // 3. 눈동자 추적
        Vector2 mouseLocal = GetLocalMousePosition();
        Vector2 eyeDir = mouseLocal.Normalized();
        float eyeDist = Math.Clamp(mouseLocal.Length() * 0.1f, 0.0f, 6.0f);
        Vector2 eyeCenter = eyeDir * eyeDist;

        DrawCircle(eyeCenter, 4.5f, new Color(1.0f, 1.0f, 1.0f, 0.95f));
        Vector2 pupilCenter = eyeCenter + eyeDir * 1.5f;
        DrawCircle(pupilCenter, 2.0f, new Color(0.0f, 0.0f, 0.2f, 1.0f));

        DrawSetTransform(Vector2.Zero, 0, Vector2.One);
    }

    private void _CreateDustParticles(int amount = 6, Color color = default)
    {
        var particles = new CpuParticles2D();
        particles.Position = GlobalPosition + new Vector2(0, 16);
        particles.Emitting = true;
        particles.OneShot = true;
        particles.Amount = amount;
        particles.Lifetime = 0.4f;
        particles.Explosiveness = 0.9f;
        particles.Spread = 60.0f;
        particles.Direction = new Vector2(0, -1);
        particles.Gravity = new Vector2(0, 50.0f);
        particles.InitialVelocityMin = 30.0f;
        particles.InitialVelocityMax = 80.0f;

        particles.Color = color;
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 1.0f));
        curve.AddPoint(new Vector2(1.0f, 0.0f));
        particles.ScaleAmountCurve = curve;
        particles.ScaleAmountMin = 1.5f;
        particles.ScaleAmountMax = 3.5f;

        GetParent().AddChild(particles);

        var timer = GetTree().CreateTimer(0.5f);
        timer.Timeout += () => particles.QueueFree();
    }
}
