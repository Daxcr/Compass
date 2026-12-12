using Raylib_cs;

namespace Compass.UI;

public class TabBar : Interactive
{
    public static TabBar? Instance { get; private set; }
    public const int BarHeight = 32;
    public const int BarPadding = 28;
    public float ScrollX = 0;
    public TabBar()
    {
        Instance = this;
        Children.Add(new MenuBar());
    }
    public override void Update()
    {
        base.Update();
        Scale.X = Raylib.GetScreenWidth();
        Scale.Y = BarHeight;
        Position.Y = BarPadding;

        TryInterceptMouseButtons();
        TryInterceptHover();
    }
    public override void Render()
    {
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, (int)Scale.X, (int)Scale.Y, BaseColour);

        // Render the actual tabs before the outlines so they appear on top
        base.Render();

        // Using DrawLine() makes it 2px thick
        // Curse OpenGL's line rasteriser
        Raylib.DrawRectangle((int)Position.X, (int)(Position.Y + Scale.Y - 1), (int)Scale.X, 1, OutlineColour);
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, (int)Scale.X, 1, OutlineColour);
    }
    public Tab NewTab()
    {
        Tab tab = new();
        tab.Position.X = (Program.Tabs.Count * Tab.Width) + ScrollX;
        tab.Position.Y = BarPadding;
        AddChild(tab);

        return tab;
    }
}
