using System.Numerics;
using Compass.Math;
using Raylib_cs;

namespace Compass.MapEditor;

public class CameraWrapper
{
    public DVector2 Target = new();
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
            Camera.Zoom *= 1.25f;
        if (scroll == -1)
            Camera.Zoom /= 1.25f;

        Camera.Offset = screenCenter;

        if (Raylib.IsMouseButtonPressed(MouseButton.Right))
            Raylib.DisableCursor();

        if (Raylib.IsMouseButtonReleased(MouseButton.Right))
            Raylib.EnableCursor();

        if (Raylib.IsMouseButtonDown(MouseButton.Right))
        {
            // Should be using double vectors, since large maps (such as 9D) can start to have a jittery camera otherwise
            DVector2 offset = -Raylib.GetMouseDelta() / Camera.Zoom * 1.5f;
            Target += offset;
            Camera.Target = (Vector2)Target;
        }
    }
}
