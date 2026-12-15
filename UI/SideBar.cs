using Raylib_cs;

namespace Compass.UI;

public class SideBar : Interactive
{
    private const int MinWidth = 250;
    private const int MaxWidth = 600;
    public static int BarWidth = 280;
    private bool Adjusting = false;
    public SideBar()
    {
        AddChild(new ActionBar());
    }
    public override void Update()
    {
        Position.X = ActionBar.BarWidth;
        Position.Y = TabBar.BarHeight + TabBar.BarPadding;
        Scale.X = BarWidth;
        Scale.Y = Raylib.GetScreenHeight() - (TabBar.BarHeight + TabBar.BarPadding);

        float mouseX = Raylib.GetMousePosition().X;

        bool hovering = float.Abs(mouseX - (BarWidth + ActionBar.BarWidth)) < 8;

        if (hovering && !Input.IsMouseButtonDown(MouseButton.Left))
            Input.SetMouseCursor(MouseCursor.ResizeEw);

        if (hovering && Input.IsMouseButtonPressed(MouseButton.Left))
            Adjusting = true;

        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
            Adjusting = false;

        if (Adjusting)
        {
            BarWidth = (int)float.Clamp(mouseX - ActionBar.BarWidth, MinWidth, MaxWidth);
            Input.SetMouseCursor(MouseCursor.ResizeEw);
            Input.ConsumeMouseButton(MouseButton.Left);
        }

        base.Update();

        TryInterceptMouseButtons();
        TryInterceptHover();
    }
    public override void Render()
    {
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, (int)Scale.X, (int)Scale.Y, BaseColour);
        Raylib.DrawRectangle((int)(Position.X + Scale.X), (int)Position.Y, 1, (int)Scale.Y, OutlineColour);

        base.Render();
    }
}
