using System.Numerics;
using Raylib_cs;

namespace Compass.UI;

public class Tab : Button
{
    public const int Width = 220;
    public Scene? Scene;
    public string TabLabel = "Hello, World!";
    public bool Busy = false;

    private bool Hovering = false;

    public override void Update()
    {
        Position.X = Program.Tabs.IndexOf(this) * Width;
        Rectangle selectionArea = new()
        {
            X = Position.X,
            Y = Position.Y - 1,
            Width = Width,
            Height = TabBar.BarHeight
        };

        if (IsClicked(selectionArea))
            Program.SelectedTab = Program.Tabs.IndexOf(this);

        Hovering = IsHovering(selectionArea);

        TryInterceptMouseButtons();
        TryInterceptHover();
    }

    public override void Render()
    {
        Rectangle selectionArea = new()
        {
            X = Position.X,
            Y = Position.Y,
            Width = Width,
            Height = TabBar.BarHeight
        };

        if (Hovering || Program.Tabs.IndexOf(this) == Program.SelectedTab)
        {
            Raylib.DrawRectangleRec(selectionArea, LightSurfaceColour);
            Raylib.DrawRectangleLinesEx(selectionArea, 0.5f, new(0, 0, 0, 50));
        }
        else
        {
            float topY = Position.Y + (TabBar.BarHeight / 4);
            float height = TabBar.BarHeight / 2;

            Raylib.DrawRectangle((int)Position.X, (int)topY, 1, (int)height, OutlineColour);
            Raylib.DrawRectangle((int)Position.X + Width, (int)topY, 1, (int)height, OutlineColour);
        }

        float textPadding = (TabBar.BarHeight - Program.Font.BaseSize) / 2f;
        Vector2 textPosition = Position + new Vector2(MathF.Round(textPadding));

        Raylib.DrawTextEx(Program.Font, TabLabel, textPosition, Program.FontSize, Program.FontSpacing, Color.White);
        DrawX();

        if (Busy)
            Program.DrawBusy((int)(Position.Y + TabBar.BarHeight));
    }

    public void UpdateScene() =>
        Scene?.Update();

    public void RenderScene() =>
        Scene?.Render();

    private const float XButtonSize = 8;
    private void DrawX()
    {
        float offsetFromRight = (TabBar.BarHeight - 1) / 2f;
        Vector2 center = Position + new Vector2(Width - offsetFromRight, offsetFromRight);

        float half = XButtonSize / 2;

        // TL => BR
        Raylib.DrawLineEx(center - new Vector2(half), center + new Vector2(half), 1, Color.LightGray);
        // TR => BL
        Raylib.DrawLineEx(center + new Vector2(half, -half), center + new Vector2(-half, half), 1, Color.LightGray);
    }
}
