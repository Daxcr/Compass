using System.Numerics;
using Raylib_cs;

namespace Compass.UI;

public class Tab : Button
{
    public const int Width = 220;
    public Scene? Scene;
    public string TabLabel = "Hello, World!";

    public override void Update()
    {
        Rectangle selectionArea = new()
        {
            X = Position.X,
            Y = Position.Y - 1,
            Width = Width,
            Height = TabBar.BarHeight
        };

        if (IsClicked(selectionArea))
            Bootstrap.Instance?.SelectedTab = Bootstrap.Instance.Tabs.IndexOf(this);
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

        if (IsHovering(selectionArea) || Bootstrap.Instance?.Tabs.IndexOf(this) == Bootstrap.Instance?.SelectedTab)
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

        float textPadding = (TabBar.BarHeight - Bootstrap.Font.BaseSize) / 2f;
        Vector2 textPosition = Position + new Vector2(MathF.Round(textPadding));

        Raylib.DrawTextEx(Bootstrap.Font, TabLabel, textPosition, Bootstrap.FontSize, 1, Color.White);
        DrawX();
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
