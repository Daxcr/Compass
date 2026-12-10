using Raylib_cs;

namespace Compass.UI;

public abstract class Button : Interactive
{
    public string ButtonLabel = string.Empty;
    public bool IsHovering(Rectangle selectionArea) =>
        Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), selectionArea);

    public bool IsClicked(Rectangle selectionArea) =>
        IsHovering(selectionArea) && Raylib.IsMouseButtonPressed(MouseButton.Left);
}
