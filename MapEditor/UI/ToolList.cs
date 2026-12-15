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
    public ToolList(MapScene scene)
    {
        Scene = scene;
    }

    public override void Update()
    {
        base.Update();

        Vector2 mousePosition = Raylib.GetMousePosition();

        Scale.X = 140;
        Scale.Y = Scene.Tools.Count * LineHeight;
        Position.X = Raylib.GetScreenWidth() - Scale.X - (Parent as ToolSelector)!.Scale.X + 1;
        Position.Y = TabBar.BarHeight + TabBar.BarPadding - 1;

        if (mousePosition.X > Position.X && mousePosition.Y > Position.Y &&
            mousePosition.X < Position.X + Scale.X && mousePosition.Y < Position.Y + Scale.Y)
        {
            HoverIndex = (int)float.Floor((mousePosition.Y - Position.Y) / LineHeight);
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

        int textOffset = (int)(Program.Font.BaseSize - Padding) / 2;

        Rectangle rect = MakeRectangle();

        Raylib.DrawRectangleRec(rect, BaseColour);
        Raylib.DrawRectangleLinesEx(rect, 1f, OutlineColour);

        Vector2 position = Position + new Vector2(Padding);

        int index = 0;
        foreach (Tool tool in Scene.Tools)
        {
            DrawOption(tool, position, index, LineHeight, textOffset);

            position.Y += LineHeight;
            index += 1;
        }
    }

    private void DrawOption(Tool tool, Vector2 position, int index, int lineHeight, int textOffset)
    {
        if (Scene.ActiveTool == tool
            || HoverIndex == index)
            DrawOptionBG(tool, position, lineHeight);

        Raylib.DrawTextEx(
            Program.Font,
            tool.Name,
            position - new Vector2(0, textOffset),
            Program.FontSize,
            Program.FontSpacing,
            Color.White
        );

        if (index == Scene.Tools.Count - 1)
            return;

        Rectangle outlineRectangle = new Rectangle
        {
            X = (int)position.X,
            Y = (int)position.Y + lineHeight - Padding,
            Width = Raylib.GetScreenWidth() - (int)Padding - (int)position.X,
            Height = 1
        };

        Raylib.DrawRectangleRec(outlineRectangle, OutlineColour);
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
