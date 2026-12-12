using Raylib_cs;

namespace Compass.Math;

public static class ExtRectangle
{
    public static Rectangle Add(Rectangle a, Rectangle b) =>
        new()
        {
            X = a.X + b.X,
            Y = a.Y + b.Y,
            Width = a.Width + b.Width,
            Height = a.Height + b.Height
        };

    public static Rectangle AddPositions(Rectangle a, Rectangle b) =>
        new()
        {
            X = a.X + b.X,
            Y = a.Y + b.Y,
            Width = a.Width,
            Height = a.Height
        };

    public static float GetRoundnessForRadius(Rectangle bounds, float radius)
    {
        float shorterSide = MathF.Min(bounds.Width, bounds.Height);
        if (shorterSide <= 0f) return 0f;

        return radius * 2f / shorterSide;
    }
}
