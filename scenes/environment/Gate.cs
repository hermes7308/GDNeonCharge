using Godot;
using System;

public partial class Gate : StaticBody2D
{
    [Export] public Area2D TargetSwitch { get; set; }
    [Export] public float OpenHeight = 48.0f;
    [Export] public float OpenDuration = 1.0f;
    [Export] public bool IsExit { get; set; } = false;

    private bool _isOpen = false;
    private float _originalY = 0.0f;

    public override void _Ready()
    {
        _originalY = Position.Y;

        if (TargetSwitch != null)
        {
            TargetSwitch.Connect(Switch.SignalName.Activated, Callable.From(OpenGate));
        }
        else
        {
            GD.PushWarning("Gate에 대상 스위치(TargetSwitch)가 연결되지 않았습니다!");
        }

        var passage = GetNodeOrNull<Area2D>("PassageArea");
        if (passage != null)
        {
            passage.BodyEntered += _OnPassageBodyEntered;
        }
    }

    public override void _Draw()
    {
        float w = 16.0f;
        float h = 48.0f;
        Color gateColor = new Color(1.0f, 0.6f, 0.2f);

        DrawRect(new Rect2(-w / 2.0f, -h / 2.0f, w, h), new Color(0.15f, 0.15f, 0.15f), true);
        DrawRect(new Rect2(-w / 2.0f, -h / 2.0f, w, h), gateColor, false, 2.0f);

        int steps = (int)(h / 8.0f);
        for (int i = 0; i < steps; i++)
        {
            float yPos = -h / 2.0f + (i * 8.0f) + 2.0f;
            DrawLine(new Vector2(-w / 2.0f + 2.0f, yPos), new Vector2(w / 2.0f - 2.0f, yPos + 4.0f), gateColor, 1.5f);
        }

        DrawLine(new Vector2(-w / 2.0f - 2.0f, -h / 2.0f), new Vector2(-w / 2.0f - 2.0f, h / 2.0f), new Color(0.4f, 0.4f, 0.4f), 2.0f);
        DrawLine(new Vector2(w / 2.0f + 2.0f, -h / 2.0f), new Vector2(w / 2.0f + 2.0f, h / 2.0f), new Color(0.4f, 0.4f, 0.4f), 2.0f);
    }

    public void OpenGate()
    {
        if (_isOpen)
            return;
        _isOpen = true;

        var passage = GetNodeOrNull<Area2D>("PassageArea");
        if (passage != null)
        {
            var tweenArea = CreateTween();
            tweenArea.TweenProperty(passage, "position:y", OpenHeight, OpenDuration)
                .SetTrans(Tween.TransitionType.Cubic)
                .SetEase(Tween.EaseType.Out);
        }

        var tween = CreateTween();
        tween.TweenProperty(this, "position:y", _originalY - OpenHeight, OpenDuration)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.Out);

        GameManager.Instance.EmitSignal(GameManager.SignalName.ScreenShakeRequested, 0.3f, 4.0f);
    }

    private void _OnPassageBodyEntered(Node2D body)
    {
        if (IsExit && _isOpen && body.IsInGroup("Player") && body is CharacterBody2D cb)
        {
            cb.SetPhysicsProcess(false);

            Vector2 targetPos = GlobalPosition;
            var passage = GetNodeOrNull<Area2D>("PassageArea");
            if (passage != null)
            {
                targetPos = passage.GlobalPosition;
            }

            var tween = CreateTween().SetParallel(true);
            tween.TweenProperty(cb, "global_position", targetPos, 0.6f)
                .SetTrans(Tween.TransitionType.Quint)
                .SetEase(Tween.EaseType.Out);
            tween.TweenProperty(cb, "scale", Vector2.Zero, 0.6f)
                .SetTrans(Tween.TransitionType.Back)
                .SetEase(Tween.EaseType.In);

            GameManager.Instance.TriggerLevelClear();
        }
    }
}
