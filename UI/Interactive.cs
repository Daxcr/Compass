using System.Numerics;
using Raylib_cs;

namespace Compass.UI;

public abstract class Interactive
{
    public static Interactive? Root;
    public static readonly Color BaseColour = new(18, 18, 24);
    public static readonly Color SurfaceColour = new(30, 30, 36);
    public static readonly Color LightSurfaceColour = new(40, 40, 48);
    public static readonly Color DarkText = new(180, 180, 192);
    public static readonly Color OutlineColour = new(40, 40, 48);
    public static readonly float Padding = 8f;
    public Vector2 Position = Vector2.Zero;
    public Vector2 Scale = Vector2.One;
    public Interactive? Parent = null;
    public List<Interactive> Children = new();

    public int LineHeight =>
        Program.Font.BaseSize + (int)Padding;

    public virtual void Update()
    {
        foreach (Interactive child in Children.ToList())
            child.Update();
    }
    public virtual void Render()
    {
        foreach (Interactive child in Children.ToList())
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

    public void AddChild(Interactive child)
    {
        Children.Add(child);
        child.Parent = this;
    }

    public void TryInterceptHover()
    {
        if (Input.IsHovering(MakeRectangle()))
            Input.ConsumeHover();
    }

    public void TryInterceptMouseButtons()
    {
        if (Input.IsHovering(MakeRectangle()))
        {
            Input.ConsumeMouseButton(MouseButton.Left);
            Input.ConsumeMouseButton(MouseButton.Middle);
            Input.ConsumeMouseButton(MouseButton.Right);
            Input.ConsumeMouseWheel();
        }
    }
}
