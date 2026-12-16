using System.Numerics;
using Compass.MapEditor.Tools;
using Compass.Math;
using Compass.UI;
using Raylib_cs;

namespace Compass.MapEditor.UI;

public class ToolList : Interactive
{
    public MapScene Scene;
    public Tool? SelectedTool;
    private int HoverIndex = -1;
    private static Texture2D Rect = Raylib.LoadTexture(Path.Combine(AppContext.BaseDirectory, "resources", "images", "rectangle.png"));
    public ToolList(MapScene scene) =>
        Scene = scene;

    public override void Update()
    {
        base.Update();

        Vector2 mousePosition = Raylib.GetMousePosition();

        Scale.X = ActionBar.BarWidth;
        Scale.Y = Raylib.GetScreenWidth() - Position.Y;
        Position.X = Raylib.GetScreenWidth() - Scale.X;
        Position.Y = TabBar.BarHeight + TabBar.BarPadding - 1;

        if (mousePosition.X > Position.X && mousePosition.Y > Position.Y &&
            mousePosition.X < Position.X + Scale.X && mousePosition.Y < Position.Y + Scale.Y)
        {
            HoverIndex = (int)float.Floor((mousePosition.Y - Position.Y) / ActionBar.BarWidth);
            CalculateHoverAndSelection();
        }
        else
        {
            // Default to -1 so nothing can be clicked
            HoverIndex = -1;
        }

        TryInterceptMouseButtons();
        TryInterceptHover();
    }

    private void CalculateHoverAndSelection()
    {
        if (HoverIndex < 0 || HoverIndex >= Scene.Tools.Count)
            return;

        Input.SetMouseCursor(MouseCursor.PointingHand);

        if (Input.IsMouseButtonPressed(MouseButton.Left))
            Scene.SetActiveTool(Scene.Tools[HoverIndex]);
    }

    public override void Render()
    {
        base.Render();

        Rectangle rect = MakeRectangle();

        Raylib.DrawRectangleRec(rect, SurfaceColour);
        Raylib.DrawRectangleLinesEx(rect, 1f, OutlineColour);

        Vector2 position = Position + new Vector2(Padding);

        int index = 0;
        foreach (Tool tool in Scene.Tools)
        {
            DrawOption(tool, position, index, ActionBar.BarWidth);

            position.Y += ActionBar.BarWidth;
            index += 1;
        }
    }

    private void DrawOption(Tool tool, Vector2 position, int index, int lineHeight)
    {
        if (Scene.ActiveTool == tool || HoverIndex == index)
            DrawOptionBG(tool, position, lineHeight);

        float availableSize = lineHeight - Padding * 2;
        float imageSize = availableSize / float.Max(Rect.Width, Rect.Height);

        Vector2 center = position - new Vector2(Padding) + new Vector2(lineHeight / 2f);
        Vector2 scaledSize = new Vector2(Rect.Width, Rect.Height) * imageSize;

        Raylib.DrawTextureEx(Rect, center - scaledSize / 2, 0, imageSize, Color.White);
    }

    private void DrawOptionBG(Tool tool, Vector2 position, int lineHeight)
    {
        Rectangle bg = new()
        {
            X = position.X - Padding + 1,
            Y = position.Y - Padding,
            Width = Scale.X,
            Height = lineHeight
        };

        Raylib.DrawRectangleRec(bg, LightSurfaceColour);

        if (Scene.ActiveTool != tool)
            return;

        Raylib.DrawLineEx(
            new Vector2(bg.X, bg.Y),
            new Vector2(bg.X, bg.Y + bg.Height),
            2, new Color(30, 191, 255)
        );
    }
}
