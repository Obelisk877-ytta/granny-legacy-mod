using UnityEngine;

namespace GrannyCheat;

internal static class Draw
{
    private static Texture2D _circle;

    public static Texture2D Circle
    {
        get
        {
            if (_circle != null) return _circle;
            _circle = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (var y = 0; y < 64; y++)
            for (var x = 0; x < 64; x++)
            {
                var dx = (x + 0.5f) / 32f - 1f;
                var dy = (y + 0.5f) / 32f - 1f;
                var d = Mathf.Sqrt(dx * dx + dy * dy);
                var a = Mathf.Clamp01(1f - d);
                a = a * a * (3f - 2f * a);
                _circle.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            _circle.Apply();
            _circle.hideFlags = HideFlags.DontSave;
            return _circle;
        }
    }

    public static void Fill(Rect r, Color c)
    {
        if (r.width <= 0f || r.height <= 0f || c.a <= 0f) return;
        if (Event.current == null || Event.current.type != EventType.Repaint) return;
        var old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    public static void Sprite(Rect r, Texture2D tex, Color c)
    {
        if (r.width <= 0f || r.height <= 0f || c.a <= 0f || tex == null) return;
        if (Event.current == null || Event.current.type != EventType.Repaint) return;
        var old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, tex);
        GUI.color = old;
    }

    public static void Round(Rect r, float radius, Color c)
    {
        if (r.width <= 0f || r.height <= 0f || c.a <= 0f) return;
        radius = Mathf.Min(radius, Mathf.Min(r.width, r.height) * 0.5f);
        if (radius < 1f)
        {
            Fill(r, c);
            return;
        }

        var ir = Mathf.CeilToInt(radius);
        for (var i = 0; i < ir; i++)
        {
            var dy = radius - i - 0.5f;
            var inset = radius - Mathf.Sqrt(Mathf.Max(0f, radius * radius - dy * dy));
            Fill(new Rect(r.x + inset, r.y + i, r.width - inset * 2f, 1f), c);
            Fill(new Rect(r.x + inset, r.yMax - i - 1f, r.width - inset * 2f, 1f), c);
        }
        Fill(new Rect(r.x, r.y + radius, r.width, r.height - radius * 2f), c);
    }

    public static void Panel(Rect r, float radius, Color fill, Color? border = null, float borderWidth = 1f)
    {
        if (border.HasValue && borderWidth > 0f)
        {
            Round(new Rect(r.x - borderWidth, r.y - borderWidth, r.width + borderWidth * 2f, r.height + borderWidth * 2f),
                radius + borderWidth, border.Value);
        }
        Round(r, radius, fill);
    }

    public static void RoundOutline(Rect r, float radius, Color c, float thickness = 1f)
    {
        if (r.width <= 0f || r.height <= 0f || c.a <= 0f) return;
        radius = Mathf.Min(radius, Mathf.Min(r.width, r.height) * 0.5f);
        if (radius < 1f)
        {
            Fill(new Rect(r.x, r.y, r.width, thickness), c);
            Fill(new Rect(r.x, r.yMax - thickness, r.width, thickness), c);
            Fill(new Rect(r.x, r.y, thickness, r.height), c);
            Fill(new Rect(r.xMax - thickness, r.y, thickness, r.height), c);
            return;
        }

        var ir = Mathf.CeilToInt(radius);
        for (var i = 0; i < ir; i++)
        {
            var dy = radius - i - 0.5f;
            var inset = radius - Mathf.Sqrt(Mathf.Max(0f, radius * radius - dy * dy));
            Fill(new Rect(r.x + inset, r.y + i, thickness, thickness), c);
            Fill(new Rect(r.xMax - inset - thickness, r.y + i, thickness, thickness), c);
            Fill(new Rect(r.x + inset, r.yMax - i - thickness, thickness, thickness), c);
            Fill(new Rect(r.xMax - inset - thickness, r.yMax - i - thickness, thickness, thickness), c);
        }
        Fill(new Rect(r.x, r.y + radius, thickness, r.height - radius * 2f), c);
        Fill(new Rect(r.xMax - thickness, r.y + radius, thickness, r.height - radius * 2f), c);
        Fill(new Rect(r.x + radius, r.y, r.width - radius * 2f, thickness), c);
        Fill(new Rect(r.x + radius, r.yMax - thickness, r.width - radius * 2f, thickness), c);
    }

    public static void Gradient(Rect r, Color a, Color b, bool horizontal = true, int steps = 32)
    {
        steps = Mathf.Max(2, steps);
        for (var i = 0; i < steps; i++)
        {
            var t0 = i / (float)steps;
            var t1 = (i + 1) / (float)steps;
            var c = Color.Lerp(a, b, (t0 + t1) * 0.5f);
            if (horizontal)
                Fill(new Rect(r.x + r.width * t0, r.y, r.width * (t1 - t0) + 0.5f, r.height), c);
            else
                Fill(new Rect(r.x, r.y + r.height * t0, r.width, r.height * (t1 - t0) + 0.5f), c);
        }
    }

    public static void Glow(Rect r, float radius, Color c, int layers = 4, float spread = 4f)
    {
        for (var i = layers; i >= 1; i--)
        {
            var e = spread * i;
            var a = c.a * (0.10f / i);
            Round(new Rect(r.x - e, r.y - e, r.width + e * 2f, r.height + e * 2f), radius + e,
                new Color(c.r, c.g, c.b, a));
        }
    }

    public static void Line(Vector2 a, Vector2 b, float thickness, Color c)
    {
        var d = b - a;
        var len = d.magnitude;
        if (len < 0.01f) return;
        var angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
        var m = GUI.matrix;
        GUIUtility.RotateAroundPivot(angle, a);
        Fill(new Rect(a.x, a.y - thickness * 0.5f, len, thickness), c);
        GUI.matrix = m;
    }
}
