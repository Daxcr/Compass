using Raylib_cs;

namespace Compass.UI;

public class SideBar : Interactive
{
    public const int BarWidth = 280;
    public const int MinibarWidth = 50;
    public override void Update()
    {
        Position.Y = TabBar.BarHeight + TabBar.BarPadding;
        Scale.X = BarWidth;
        Scale.Y = Raylib.GetScreenHeight() - (TabBar.BarHeight + TabBar.BarPadding);
        base.Update();
    }
    public override void Render()
    {
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, (int)Scale.X, (int)Scale.Y, BaseColour);
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, MinibarWidth, (int)Scale.Y, SurfaceColour);

        Raylib.DrawRectangle((int)(Position.X + Scale.X), (int)Position.Y, 1, (int)Scale.Y, OutlineColour);
        Raylib.DrawRectangle((int)(Position.X + MinibarWidth), (int)Position.Y, 1, (int)Scale.Y, OutlineColour);
        base.Render();
    }
}
