using Compass.UI;
using Raylib_cs;

namespace Compass.MapEditor.UI;

public class ObjectSelector : Interactive
{
    public override void Render()
    {
        base.Render();

        Scale.X = 240;
        Scale.Y = Raylib.GetScreenHeight() - (Padding * 2) - TabBar.BarHeight;
        Position.X = Raylib.GetScreenWidth() - Padding - Scale.X;
        Position.Y = TabBar.BarHeight + Padding;

        Raylib.DrawRectangleRounded(MakeRectangle(), 0.025f, 12, BaseColour);
        Raylib.DrawRectangleRoundedLines(MakeRectangle(), 0.025f, 12, OutlineColour);
    }
}
