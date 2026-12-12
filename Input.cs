using System.Numerics;
using Raylib_cs;

namespace Compass;

public static class Input
{
    private static List<MouseButton> ConsumedMouseButtons = new();
    private static List<KeyboardKey> ConsumedKeys = new();
    private static Vector2 MousePosition = new();
    private static bool MouseHoverConsumed = false;
    private static bool ScrollConsumed = false;
    private static MouseCursor CurrentMouseCursor = MouseCursor.Default;
    private static MouseCursor? _MouseCursor = null;

    public static void Reset()
    {
        ConsumedMouseButtons.Clear();
        ConsumedKeys.Clear();
        MousePosition = Raylib.GetMousePosition();
        MouseHoverConsumed = false;
        ScrollConsumed = false;
        _MouseCursor = null;
    }

    public static bool IsMouseButtonDown(MouseButton button) =>
        Raylib.IsMouseButtonDown(button) && !ConsumedMouseButtons.Contains(button);
    public static bool IsMouseButtonUp(MouseButton button) =>
        Raylib.IsMouseButtonUp(button) || ConsumedMouseButtons.Contains(button);
    public static bool IsMouseButtonPressed(MouseButton button) =>
        Raylib.IsMouseButtonPressed(button) && !ConsumedMouseButtons.Contains(button);
    public static bool IsMouseButtonReleased(MouseButton button) =>
        Raylib.IsMouseButtonReleased(button) && !ConsumedMouseButtons.Contains(button);

    public static bool IsKeyDown(KeyboardKey key) =>
        Raylib.IsKeyDown(key) && !ConsumedKeys.Contains(key);
    public static bool IsKeyUp(KeyboardKey key) =>
        Raylib.IsKeyUp(key) || ConsumedKeys.Contains(key);
    public static bool IsKeyPressed(KeyboardKey key) =>
        Raylib.IsKeyPressed(key) && !ConsumedKeys.Contains(key);
    public static bool IsKeyReleased(KeyboardKey key) =>
        Raylib.IsKeyReleased(key) && !ConsumedKeys.Contains(key);

    public static void ConsumeMouseButton(MouseButton button) =>
        ConsumedMouseButtons.Add(button);

    public static void ConsumeKey(KeyboardKey key) =>
        ConsumedKeys.Add(key);

    public static bool IsHovering(Rectangle rect) =>
        Raylib.CheckCollisionPointRec(MousePosition, rect) && !MouseHoverConsumed;
    public static bool IsHovering(Rectangle rect, Vector2 mousePosition) =>
        Raylib.CheckCollisionPointRec(mousePosition, rect) && !MouseHoverConsumed;
    public static void ConsumeHover() =>
        MouseHoverConsumed = true;

    public static float GetMouseWheelMove() =>
        ScrollConsumed ? 0f : Raylib.GetMouseWheelMove();
    public static void ConsumeMouseWheel() =>
        ScrollConsumed = true;

    public static void SetMouseCursor(MouseCursor cursor) =>
        _MouseCursor ??= cursor;

    public static void ApplyMouseCursor()
    {
        if (_MouseCursor == CurrentMouseCursor)
            return;

        CurrentMouseCursor = _MouseCursor ?? MouseCursor.Default;
        Raylib.SetMouseCursor(CurrentMouseCursor);
    }
}
