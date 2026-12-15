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
    private static readonly float MinimumZoom = float.Pow(1.35f, -20f);
    private static readonly float MaximumZoom = float.Pow(1.35f, 16f);
    private Vector2 MousePosOnPan;

    public void Update(MapScene parent)
    {
        Vector2 screenCenter = Raylib.GetScreenCenter();

        int scroll = System.Math.Sign(Input.GetMouseWheelMove());

        if (scroll != 0)
            parent.IsDirty = true;

        if (scroll == 1)
            Camera.Zoom *= 1.35f;
        if (scroll == -1)
            Camera.Zoom /= 1.35f;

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

            parent.IsDirty = true;
        }
    }
}
