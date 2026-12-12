using System.Numerics;
using Raylib_cs;

namespace Compass.UI;

public class MenuBar : Interactive
{
    public MenuBar()
    {
        // We don't want window decorations for hyprland users
        // Screw them
        if (Program.IsHypr())
            return;

        Children.Add(new CloseButton());
        Children.Add(new MaximiseButton());
        Children.Add(new MinimiseButton());
    }

    public override void Update()
    {
        base.Update();

        Scale.X = Raylib.GetScreenWidth();
        Scale.Y = TabBar.BarPadding;

        DragIfNeeded(MakeRectangle());
        TryInterceptMouseButtons();
        TryInterceptHover();
    }

    public override void Render()
    {
        Raylib.DrawRectangleRec(MakeRectangle(), SurfaceColour);

        Raylib.DrawTextEx(Program.Font, "File", new Vector2(8, 7), Program.FontSize, Program.FontSpacing, DarkText);
        Raylib.DrawTextEx(Program.Font, "Edit", new Vector2(52, 7), Program.FontSize, Program.FontSpacing, DarkText);
        Raylib.DrawTextEx(Program.Font, "View", new Vector2(98, 7), Program.FontSize, Program.FontSpacing, DarkText);

        base.Render();
    }

    private bool Dragging = false;
    private Vector2 GrabOffset;

    public void DragIfNeeded(Rectangle dragRegion)
    {
        if (Raylib.IsWindowMaximized())
            return;

        Vector2 mousePosition = Raylib.GetMousePosition();

        if (Input.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(mousePosition, dragRegion))
        {
            Dragging = true;
            GrabOffset = mousePosition;
        }

        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
            Dragging = false;

        // The mouse position stays stale until it moves
        if (!Dragging || Raylib.GetMouseDelta() == Vector2.Zero)
            return;

        Vector2 position = Raylib.GetWindowPosition() + mousePosition - GrabOffset;
        Raylib.SetWindowPosition((int)position.X, (int)position.Y);
    }

    private class CloseButton : Button
    {
        private Color colour = Color.LightGray;
        public override void Update()
        {
            float half = TabBar.BarPadding / 2f;
            Position.X = Raylib.GetScreenWidth() - half;
            Position.Y = half;

            float hitboxSize = 12;

            Rectangle rect = new()
            {
                X = Position.X - (hitboxSize / 2f),
                Y = Position.Y - (hitboxSize / 2f),
                Width = hitboxSize,
                Height = hitboxSize,
            };

            colour = IsHovering(rect) ? Color.White : Color.LightGray;

            if (IsClicked(rect))
                Raylib.CloseWindow(); // Anything drawn after throws lmao. That should probably be fixed
        }

        private const float XButtonSize = 8;
        public override void Render()
        {
            float half = XButtonSize / 2;

            // TL => BR
            Raylib.DrawLineEx(Position - new Vector2(half), Position + new Vector2(half), 1, colour);
            // TR => BL
            Raylib.DrawLineEx(Position + new Vector2(half, -half), Position + new Vector2(-half, half), 1, colour);
        }
    }

    private class MaximiseButton : Button
    {
        private Color colour = Color.LightGray;
        private const float Offset = 24;
        public override void Update()
        {
            float half = TabBar.BarPadding / 2f;
            Position.X = Raylib.GetScreenWidth() - half - Offset;
            Position.Y = half;

            float hitboxSize = 12;

            Rectangle rect = new()
            {
                X = Position.X - (hitboxSize / 2f),
                Y = Position.Y - (hitboxSize / 2f),
                Width = hitboxSize,
                Height = hitboxSize,
            };

            colour = IsHovering(rect) ? Color.White : Color.LightGray;

            if (IsClicked(rect))
            {
                if (Raylib.IsWindowMaximized())
                {
                    Raylib.RestoreWindow();
                    return;
                }

                Raylib.MaximizeWindow();
            }
        }

        private const float SquareButtonSize = 10;
        public override void Render()
        {
            Rectangle rect = new()
            {
                X = Position.X - (SquareButtonSize / 2f),
                Y = Position.Y - (SquareButtonSize / 2f),
                Width = SquareButtonSize,
                Height = SquareButtonSize,
            };
            Raylib.DrawRectangleLinesEx(rect, 1.15f, colour);
        }
    }

    private class MinimiseButton : Button
    {
        private Color colour = Color.LightGray;
        private const float Offset = 48;
        public override void Update()
        {
            float half = TabBar.BarPadding / 2f;
            Position.X = Raylib.GetScreenWidth() - half - Offset;
            Position.Y = half;

            float hitboxSize = 12;

            Rectangle rect = new()
            {
                X = Position.X - (hitboxSize / 2f),
                Y = Position.Y - (hitboxSize / 2f),
                Width = hitboxSize,
                Height = hitboxSize,
            };

            colour = IsHovering(rect) ? Color.White : Color.LightGray;

            if (IsClicked(rect))
                Raylib.MinimizeWindow();
        }

        private const float LineButtonSize = 10;
        public override void Render()
        {
            Vector2 startPos = Position - new Vector2(LineButtonSize / 2f, 0);
            Vector2 endPos = Position + new Vector2(LineButtonSize / 2f, 0);
            Raylib.DrawLineEx(startPos, endPos, 1.15f, colour);
        }
    }
}
