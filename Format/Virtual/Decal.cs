using Raylib_cs;

namespace Compass.Format.Virtual;

public class Decal : Object
{
    public static readonly Color DefaultColour = new(200, 200, 40, 120);

    public override void Render()
    {
        Rectangle rect = new()
        {
            X = Position.X + Parent.Position.X - 2,
            Y = Position.Y + Parent.Position.Y - 2,
            Width = 4,
            Height = 4
        };

        Raylib.DrawRectangleRec(rect, DefaultColour);
    }

    public override void Update() { }
}
