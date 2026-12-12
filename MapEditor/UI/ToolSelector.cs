using Compass.Math;
using Compass.UI;
using Raylib_cs;

namespace Compass.MapEditor.UI;

public class ToolSelector : Interactive
{
    public ToolSelector()
    {
        AddChild(new ToolList());
    }

    public override void Update()
    {
        base.Update();

        TryInterceptMouseButtons();
        TryInterceptHover();
    }

    public override void Render()
    {
        base.Render();

        Scale.X = 240;
        Scale.Y = Raylib.GetScreenHeight() - (Padding * 2) - TabBar.BarHeight - TabBar.BarPadding;
        Position.X = Raylib.GetScreenWidth() - Padding - Scale.X;
        Position.Y = TabBar.BarHeight + Padding + TabBar.BarPadding;

        Rectangle rect = MakeRectangle();

        Raylib.DrawRectangleRounded(rect, ExtRectangle.GetRoundnessForRadius(rect, 5), 12, BaseColour);
        Raylib.DrawRectangleRoundedLines(rect, ExtRectangle.GetRoundnessForRadius(rect, 5), 12, OutlineColour);
    }
}
