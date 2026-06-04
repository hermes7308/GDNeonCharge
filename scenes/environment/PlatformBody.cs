using Godot;
using System;

public partial class PlatformBody : AnimatableBody2D
{
    public override void _Draw()
    {
        float w = 64.0f;
        float h = 12.0f;
        Color platColor = new Color(0.2f, 0.7f, 1.0f);

        // 글로우
        DrawRect(new Rect2(-w / 2.0f, -h / 2.0f, w, h), new Color(0.2f, 0.7f, 1.0f, 0.25f), false, 3.0f);
        // 메인 프레임
        DrawRect(new Rect2(-w / 2.0f, -h / 2.0f, w, h), platColor, false, 1.5f);

        // 내부 무늬
        DrawLine(new Vector2(-w / 2.0f + 8.0f, 0), new Vector2(w / 2.0f - 8.0f, 0), platColor, 1.0f);
        DrawCircle(new Vector2(-w / 4.0f, 0), 2.0f, platColor);
        DrawCircle(new Vector2(w / 4.0f, 0), 2.0f, platColor);
    }
}
