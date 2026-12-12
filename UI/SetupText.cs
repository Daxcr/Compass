using System.Numerics;
using Raylib_cs;

namespace Compass.UI;

public class SetupText : Interactive
{
    public const int VerticalOffset = 30;
    private const float FooterScale = 0.5f;
    public string Footer { get; set
        {
            field = value;
            FooterSize = Raylib.MeasureTextEx(Program.LargeFont, value, Program.LargeFontSize * FooterScale, Program.FontSpacing);
        }
    } = "Please select your Celeste folder:";
    private string Title = "Welcome";
    private Vector2 TitleSize;
    private Vector2 FooterSize;
    public SetupText()
    {
        TitleSize = Raylib.MeasureTextEx(Program.LargeFont, Title, Program.LargeFontSize, Program.FontSpacing);
        FooterSize = Raylib.MeasureTextEx(Program.LargeFont, Footer, Program.LargeFontSize * FooterScale, Program.FontSpacing);

        AddChild(new VersionNumber());
        AddChild(new SetupButton());
    }
    public override void Render()
    {
        Vector2 titlePosition = Raylib.GetScreenCenter() - (TitleSize / 2) - new Vector2(0, VerticalOffset);
        Vector2 footerPosition = Raylib.GetScreenCenter() - (FooterSize / 2) + new Vector2(0, VerticalOffset);

        Raylib.DrawTextEx(Program.LargeFont, Title, titlePosition, Program.LargeFontSize, Program.FontSpacing, Color.White);
        Raylib.DrawTextEx(Program.LargeFont, Footer, footerPosition, Program.LargeFontSize * FooterScale, Program.FontSpacing, Color.White);
        base.Render();
    }
}
