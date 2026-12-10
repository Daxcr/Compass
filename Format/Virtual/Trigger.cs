using System.Numerics;
using Raylib_cs;

namespace Compass.Format.Virtual;

public class Trigger : Object
{
    public Vector2 Dimensions = new(8);
    public static readonly Color DefaultColour = new(20, 160, 110, 40);

    public override void Render()
    {
        Rectangle rect = new()
        {
            X = Position.X + Parent.Position.X,
            Y = Position.Y + Parent.Position.Y,
            Width = Dimensions.X,
            Height = Dimensions.Y
        };
        Raylib.DrawRectangle((int)(Position.X + Parent.Position.X), (int)(Position.Y + Parent.Position.Y), (int)Dimensions.X, (int)Dimensions.Y, DefaultColour);
        Raylib.DrawRectangleLinesEx(rect, 1, DefaultColour);

        Vector2 textSize = Raylib.MeasureTextEx(Bootstrap.LargeFont, Self!.__name, 5, 0.12f);

        Vector2 center = new(
            rect.X + (Dimensions.X - textSize.X) / 2,
            rect.Y + (Dimensions.Y - textSize.Y) / 2
        );
        Vector2 shadow = center + new Vector2(0, 0.4f);

        Raylib.DrawTextEx(Bootstrap.LargeFont, Self!.__name, shadow, 5, 0.12f, new Color(0, 0, 0, 80));
        Raylib.DrawTextEx(Bootstrap.LargeFont, Self!.__name, center, 5, 0.12f, Color.White);
    }

    public override void Create() { }
    public override void Update() { }
}
