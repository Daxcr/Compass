using System.Diagnostics;
using System.Numerics;
using Compass.Math;
using Raylib_cs;

namespace Compass.UI;

public class Toast
{
    public static Vector2 ToastPosition { private get; set; }
    public static List<Toast> Toasts = new();
    public string Message;
    public float TargetOffsetY = 0f;
    public Vector2 Position;
    public const float Height = 30f;
    private float Width = 0f;
    private float Opacity = 1f;
    private ToastType Type = ToastType.Normal;

    public enum ToastType { Normal, Bad, VeryBad, EndOfTheWorld }
    private static Color GetToastColour(ToastType type) =>
        type switch
        {
            ToastType.Bad => new(60, 60, 100),
            ToastType.VeryBad => new(100, 50, 50),
            ToastType.EndOfTheWorld => new(255, 0, 0),
            _ => new(80, 80, 92)
        };

    public void Update()
    {
        Position.X = ToastPosition.X;
        Position.Y = float.Lerp(Position.Y, ToastPosition.Y + TargetOffsetY, Raylib.GetFrameTime() * 20);
    }

    public static void UpdateToasts()
    {
        foreach (Toast toast in Toasts.ToList())
            toast.Update();
    }

    public void Render()
    {
        Rectangle rect = new()
        {
            X = Position.X,
            Y = Position.Y - Height, // Vertically offset them by their height, so they are positioned based on their bottom
            Width = Width,
            Height = Height
        };

        Color colour = GetToastColour(Type);
        colour.A = (byte)(colour.A * Opacity);

        Raylib.DrawRectangleRounded(rect, ExtRectangle.GetRoundnessForRadius(rect, 6), 8, colour);

        int lineThickness = 2;
        Color border = Color.Black;
        border.A = (byte)(40 * Opacity);

        Raylib.DrawRectangleRoundedLinesEx(rect, ExtRectangle.GetRoundnessForRadius(rect, 6), 8, lineThickness, border);

        Vector2 messagePosition = Position;

        float fontHeight = Program.Font.BaseSize;
        messagePosition.Y += (Height - fontHeight) / 2f;

        messagePosition.Y -= Height;
        messagePosition.X += 6;

        Raylib.DrawTextEx(Program.Font, Message, messagePosition, Program.FontSize, Program.FontSpacing, new Color((byte)255, (byte)255, (byte)255, (byte)(255 * Opacity)));
    }

    public static void RenderToasts()
    {
        foreach (Toast toast in Toasts.ToList())
            toast.Render();
    }

    public Toast(string message)
    {
        Position = ToastPosition + new Vector2(0, Height);
        Message = message;
        _ = FadeOut();
    }

    private async Task FadeOut()
    {
        const int fade = 500;
        const int wait = 5000;

        await Task.Delay(wait);

        Stopwatch fadeTimer = Stopwatch.StartNew();
        while (Opacity > 0f)
        {
            Opacity = MathF.Max(1f - (float)fadeTimer.Elapsed.TotalMilliseconds / fade, 0f);
            await Task.Delay(16); // 0.016s, or about 60fps
        }

        Toasts.Remove(this);
    }

    public static void CreateToast(ToastType type, string message)
    {
        foreach (Toast toast in Toasts)
            toast.TargetOffsetY -= Height + Interactive.Padding;

        float width = Raylib.MeasureTextEx(Program.Font, message, Program.FontSize, Program.FontSpacing).X;
        width += Interactive.Padding * 2;

        Toast newToast = new Toast(message)
        {
            Type = type,
            Width = width
        };

        Toasts.Add(
            newToast
        );
    }
}
