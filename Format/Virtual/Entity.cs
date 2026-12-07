using Raylib_cs;

namespace Compass.Format.Virtual;

public class Entity : Object
{
    public static readonly Color DefaultColour = new(160, 20, 110, 120);

    public override void Create() { }
    public override void Render()
    {
        Rectangle rect = new()
        {
            X = Position.X + Parent.Position.X - 2,
            Y = Position.Y + Parent.Position.Y - 2,
            Width = 4,
            Height = 4
        };

        if (Self!.Attributes.TryGetValue("width", out object? widthObj))
        {
            float width = Convert.ToSingle(widthObj);
            rect.X = Position.X + Parent.Position.X;
            rect.Width = width;
        }

        if (Self!.Attributes.TryGetValue("height", out object? heightObj))
        {
            float height = Convert.ToSingle(heightObj);
            rect.Y = Position.Y + Parent.Position.Y;
            rect.Height = height;
        }

        Raylib.DrawRectangleRec(rect, DefaultColour);
    }

    public override void Update() { }
}
