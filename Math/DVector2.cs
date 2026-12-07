using System.Numerics;

namespace Compass.Math;

public struct DVector2
{
    public double X;
    public double Y;

    public DVector2(double x, double y) =>
        (X, Y) = (x, y);

    public DVector2(double value) =>
        (X, Y) = (value, value);

    public static DVector2 operator +(DVector2 a, DVector2 b) =>
        new(a.X + b.X, a.Y + b.Y);

    public static DVector2 operator -(DVector2 a, DVector2 b) =>
        new(a.X - b.X, a.Y - b.Y);

    public static DVector2 operator *(DVector2 vector, double scalar) =>
        new(vector.X * scalar, vector.Y * scalar);

    public static implicit operator DVector2(Vector2 vector) =>
        new(vector.X, vector.Y);

    public static explicit operator Vector2(DVector2 vector) =>
        new((float)vector.X, (float)vector.Y);
}
