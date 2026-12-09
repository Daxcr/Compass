using Raylib_cs;

namespace Compass.UI;

public class Container : Interactive
{
    public override void Render()
    {
        Rectangle rect = new()
        {
            X = Position.X,
            Y = Position.Y,
            Width = Scale.X,
            Height = Scale.Y
        };
        Raylib.DrawRectangleRounded(rect, 8, 12, Color.Black);

        base.Render();
    }
}
