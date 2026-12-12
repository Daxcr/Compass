using Compass.Math;
using Compass.UI;
using Raylib_cs;

namespace Compass.MapEditor.UI;

public class ToolList : Interactive
{
    public override void Update()
    {
        base.Update();

        TryInterceptMouseButtons();
        TryInterceptHover();
    }

    public override void Render()
    {
        base.Render();

        Scale.X = 140;
        Scale.Y = Children.Count * 14 + (Padding * 2);
        Position.X = Raylib.GetScreenWidth() - (Padding * 2) - Scale.X - (Parent as ToolSelector)!.Scale.X;
        Position.Y = TabBar.BarHeight + Padding + TabBar.BarPadding;

        Rectangle rect = MakeRectangle();

        Raylib.DrawRectangleRounded(rect, ExtRectangle.GetRoundnessForRadius(rect, 5), 12, BaseColour);
        Raylib.DrawRectangleRoundedLines(rect, ExtRectangle.GetRoundnessForRadius(rect, 5), 12, OutlineColour);
    }
}
