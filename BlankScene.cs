using System.Numerics;
using Compass.UI;
using Raylib_cs;

namespace Compass;

public class BlankScene : Scene
{
    public BlankScene(Tab tab) : base(tab) { }

    public override void Render()
    {
        SetUniformsToDefault();
        DrawDefaultBG();

        Vector2 middle = Raylib.GetScreenCenter();
        middle.X += (SideBar.BarWidth + ActionBar.BarWidth) / 2f;

        Vector2 offset = Raylib.MeasureTextEx(Program.LargeFont, "Compass", Program.LargeFontSize, Program.FontSpacing) / 2f;
        middle -= offset;

        Raylib.DrawTextEx(Program.LargeFont, "Compass", middle, Program.LargeFontSize, Program.FontSpacing, new Color(100, 100, 100, 60));
    }
    public override void Update() { }
    public override void SetTabLabel() { }
    public override void Destroy() { }
}
