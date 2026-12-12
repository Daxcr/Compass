using Raylib_cs;

namespace Compass.UI;

public class ActionBar : Interactive
{
    public const int BarWidth = 50;
    public override void Update()
    {
        Position.X = 0;
        Position.Y = TabBar.BarHeight + TabBar.BarPadding;
        Scale.X = BarWidth;
        Scale.Y = Raylib.GetScreenHeight() - (TabBar.BarHeight + TabBar.BarPadding);

        base.Update();

        TryInterceptMouseButtons();
        TryInterceptHover();
    }
    public override void Render()
    {
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, ActionBar.BarWidth, (int)Scale.Y, SurfaceColour);
        Raylib.DrawRectangle((int)(Position.X + BarWidth), (int)Position.Y, 1, (int)Scale.Y, OutlineColour);

        base.Render();
    }
}
