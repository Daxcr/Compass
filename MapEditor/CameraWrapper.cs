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

    private bool Panning = false;
    private bool TryPanning = false;
    private static float MinimumZoom = 0.0019342813f;
    private static float MaximumZoom = 135.52528f;
    private Vector2 MousePosOnPan;

    public void Update(Scene parent)
    {
        Vector2 screenCenter = Raylib.GetScreenCenter();

        int scroll = System.Math.Sign(Input.GetMouseWheelMove());

        if (scroll == 1)
            Camera.Zoom *= 1.25f;
        if (scroll == -1)
            Camera.Zoom /= 1.25f;

        Camera.Zoom = float.Clamp(Camera.Zoom, MinimumZoom, MaximumZoom);

        Camera.Offset = screenCenter;

        if (Input.IsMouseButtonPressed(MouseButton.Right))
        {
            MousePosOnPan = Raylib.GetMousePosition();

            TryPanning = true;
        }

        if (Raylib.IsMouseButtonReleased(MouseButton.Right))
        {
            Raylib.EnableCursor();
            Raylib.SetMousePosition((int)MousePosOnPan.X, (int)MousePosOnPan.Y);

            TryPanning = false;
            Panning = false;
        }

        if (TryPanning &&
            Vector2.Distance(MousePosOnPan, Raylib.GetMousePosition()) > 12)
        {
            Raylib.DisableCursor();
            TryPanning = false;
            Panning = true;
        }

        if (Panning)
        {
            // Should be using double vectors, since large maps (such as 9D) can start to have a jittery camera otherwise
            DVector2 offset = -Raylib.GetMouseDelta() / Camera.Zoom * 1.5f;
            Target += offset;
            Camera.Target = (Vector2)Target;
            Raylib.SetMousePosition((int)MousePosOnPan.X, (int)MousePosOnPan.Y);
        }
    }
}
