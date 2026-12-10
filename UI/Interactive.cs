using System.Numerics;
using Raylib_cs;

namespace Compass.UI;

public abstract class Interactive
{
    public static Interactive? Root;
    public static readonly Color BaseColour = new(16, 16, 20);
    public static readonly Color SurfaceColour = new(18, 18, 23);
    public static readonly Color LightSurfaceColour = new(40, 40, 48);
    public static readonly Color DarkText = new(180, 180, 192);
    public static readonly Color OutlineColour = new(35, 35, 42);
    public static readonly float Padding = 12f;
    public Vector2 Position = Vector2.Zero;
    public Vector2 Scale = Vector2.One;
    public List<Interactive> Children = new();

    public virtual void Update()
    {
        foreach (Interactive child in Children)
            child.Update();
    }
    public virtual void Render()
    {
        foreach (Interactive child in Children)
            child.Render();
    }

    public Rectangle MakeRectangle() =>
        new()
        {
            X = Position.X,
            Y = Position.Y,
            Width = Scale.X,
            Height = Scale.Y
        };
}
