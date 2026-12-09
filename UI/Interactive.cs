using System.Numerics;

namespace Compass.UI;

public abstract class Interactive
{
    public Vector2 Position = Vector2.Zero;
    public Vector2 Scale = Vector2.One;
    public List<Interactive> Children = new();
    public virtual void Render()
    {
        foreach (Interactive child in Children)
            child.Render();
    }
}
