using System.Numerics;
using Raylib_cs;

namespace Compass.UI;

public class VersionNumber : Interactive
{
    public override void Render()
    {
        Raylib.DrawTextEx(Program.Font, $"Version: {Program.Version}", new Vector2(10), Program.FontSize, 0f, Color.Gray);
        base.Render();
    }
}
