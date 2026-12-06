using System.Numerics;
using Raylib_cs;

namespace Compass.MapEditor;

public class CameraWrapper
{
    public Camera2D Camera = new()
    {
        Zoom = 1f,
        Target = Vector2.Zero
    };

    public void Update(Scene parent)
    {
        Vector2 screenCenter = Raylib.GetScreenCenter();

        int scroll = System.Math.Sign(Raylib.GetMouseWheelMove());

        if (scroll == 1)
            Camera.Zoom *= 1.15f;
        if (scroll == -1)
            Camera.Zoom /= 1.15f;

        Camera.Offset = screenCenter;

        if (Raylib.IsMouseButtonPressed(MouseButton.Right))
            Raylib.DisableCursor();

        if (Raylib.IsMouseButtonReleased(MouseButton.Right))
            Raylib.EnableCursor();

        if (Raylib.IsMouseButtonDown(MouseButton.Right))
        {
            Vector2 offset = -Raylib.GetMouseDelta() / Camera.Zoom * 1.5f;
            Camera.Target += offset;
        }
    }
}
