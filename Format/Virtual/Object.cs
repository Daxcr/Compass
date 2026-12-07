using System.Numerics;

namespace Compass.Format.Virtual;

public abstract class Object
{
    public required Room Parent;
    public Element? Self;
    public Vector2 Position;
    public abstract void Create();
    public abstract void Update();
    public abstract void Render();
}
