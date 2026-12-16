using System.Numerics;
using Compass.MapEditor.Tools;
using Compass.UI;
using Raylib_cs;

namespace Compass.MapEditor.UI;

public class ToolSelector : Interactive
{
    public List<ToolChoice> Choices = new();
    public MapScene Scene;
    private int HoverIndex = -1;
    private int ChoicesOnScreen = 0;
    public ToolSelector(MapScene scene)
    {
        Scene = scene;
        AddChild(new ToolList(scene));
    }

    public void Refresh()
    {
        Choices = Scene.ActiveTool?.GetChoices() ?? new();
    }

    public override void Update()
    {
        base.Update();

        Scale.X = 240;
        Scale.Y = Raylib.GetScreenHeight() - TabBar.BarHeight - TabBar.BarPadding;
        Position.X = Raylib.GetScreenWidth() - Scale.X - ActionBar.BarWidth;
        Position.Y = TabBar.BarHeight + TabBar.BarPadding;

        Vector2 mousePosition = Raylib.GetMousePosition();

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

        ChoicesOnScreen = (int)float.Min(
            float.Ceiling(Scale.Y / LineHeight),
            Choices.Count
        );

        TryInterceptMouseButtons();
        TryInterceptHover();
    }

    private void CalculateHoverAndSelection()
    {
        if (HoverIndex < 0 || HoverIndex >= Choices.Count)
            return;

        Input.SetMouseCursor(MouseCursor.PointingHand);

        if (Input.IsMouseButtonPressed(MouseButton.Left))
            Scene.ActiveTool?.SetChoice(Choices[HoverIndex].ID);
    }

    public override void Render()
    {
        Rectangle rect = MakeRectangle();
        Rectangle line = new()
        {
            X = Position.X,
            Y = Position.Y,
            Width = 1,
            Height = Scale.Y
        };

        Raylib.DrawRectangleRec(rect, BaseColour);
        Raylib.DrawRectangleRec(line, OutlineColour);

        DrawOptions();

        base.Render();
    }

    private void DrawOptions()
    {
        Vector2 position = Position + new Vector2(Padding);
        int textOffset = (int)(Program.Font.BaseSize - Padding) / 2;

        for (int i = 0; i < ChoicesOnScreen; i++)
        {
            ToolChoice choice = Choices[i];
            DrawOption(choice, position, i, LineHeight, textOffset);
            position.Y += LineHeight;
        }
    }

    private void DrawOption(ToolChoice choice, Vector2 position, int index, int lineHeight, int textOffset)
    {
        bool isActive = Scene.ActiveTool!.IsActiveID(choice.ID);
        if (isActive || HoverIndex == index)
            DrawOptionBG(choice, position, lineHeight, isActive);

        Raylib.DrawTextEx(
            Program.Font,
            choice.Name,
            position - new Vector2(0, textOffset),
            Program.FontSize,
            Program.FontSpacing,
            Color.White
        );

        if (isActive || HoverIndex == index)
            return; // Don't draw an outline if it already has a base colour, since it looks ugly otherwise

        Rectangle outlineRectangle = new Rectangle
        {
            X = (int)position.X,
            Y = (int)position.Y + lineHeight - Padding,
            Width = Scale.X - (int)(Padding * 2),
            Height = 1
        };

        Raylib.DrawRectangleRec(outlineRectangle, OutlineColour);
    }

    private void DrawOptionBG(ToolChoice choice, Vector2 position, int lineHeight, bool isActive)
    {
        Rectangle bg = new()
        {
            X = position.X - Padding + 1,
            Y = position.Y - Padding,
            Width = Scale.X,
            Height = lineHeight
        };

        Raylib.DrawRectangleRec(bg, LightSurfaceColour);

        if (!isActive)
            return;

        Raylib.DrawLineEx(
            new Vector2(bg.X, bg.Y),
            new Vector2(bg.X, bg.Y + bg.Height),
            2, new Color(30, 191, 255)
        );
    }
}
