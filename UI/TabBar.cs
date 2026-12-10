using Raylib_cs;

namespace Compass.UI;

public class TabBar : Interactive
{
    public static TabBar? Instance { get; private set; }
    public const int BarHeight = 36;
    public float ScrollX = 0;
    public static float BarPadding = 150; // Should be changed later to be automatically calculated from MenuBar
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
    }
    public override void Render()
    {
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, (int)Scale.X, (int)Scale.Y, BaseColour);
        // Using DrawLine() makes it 2px thick
        // Curse OpenGL's line rasteriser
        Raylib.DrawRectangle((int)Position.X, (int)(Position.Y + Scale.Y - 1), (int)Scale.X, 1, OutlineColour);

        // Tabs should be children, so they need to render afterwards
        base.Render();
    }
    public Tab NewTab(Scene scene)
    {
        Tab tab = new() { Scene = scene };
        tab.Position.X = BarPadding + (Bootstrap.Instance!.Tabs.Count * Tab.Width) + ScrollX;
        Children.Add(tab);

        scene.Tab = tab;
        scene.SetTabLabel();

        return tab;
    }
}
