using System.Numerics;
using Raylib_cs;

namespace Compass.UI;

public class MenuBar : Interactive
{
    public override void Render()
    {
        Raylib.DrawTextEx(Bootstrap.Font, "File", new Vector2(10, 10), Bootstrap.FontSize, 1, DarkText);
        Raylib.DrawTextEx(Bootstrap.Font, "Edit", new Vector2(54, 10), Bootstrap.FontSize, 1, DarkText);
        Raylib.DrawTextEx(Bootstrap.Font, "View", new Vector2(100, 10), Bootstrap.FontSize, 1, DarkText);
    }
}
