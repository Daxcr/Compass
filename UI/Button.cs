using Raylib_cs;

namespace Compass.UI;

public abstract class Button : Interactive
{
    public string ButtonLabel = string.Empty;
    public bool IsHovering(Rectangle selectionArea) =>
        Input.IsHovering(selectionArea);

    public bool IsClicked(Rectangle selectionArea)
    {
        bool clicked = IsHovering(selectionArea) && Input.IsMouseButtonPressed(MouseButton.Left);
        if (clicked)
            Input.ConsumeMouseButton(MouseButton.Left);

        return clicked;
    }
}
