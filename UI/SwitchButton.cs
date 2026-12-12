using Compass.Math;
using Raylib_cs;

namespace Compass.UI;

public class SwitchButton : Button
{
    public Color DeselectedColour = new(0, 0, 0, 50);
    public Color SelectedColour = new(160, 160, 180);
    public Color TextColour = Color.White;
    public bool Selected = false;
    public Action? Callback;

    public override void Update()
    {
        Rectangle rect = MakeRectangle();

        if (IsClicked(rect))
        {
            Selected = !Selected;
            Callback?.Invoke();
        }

        TryInterceptMouseButtons();
        TryInterceptHover();
    }

    public override void Render()
    {
        Rectangle rect = MakeRectangle();
        Color colour = Selected ? SelectedColour : DeselectedColour;

        Raylib.DrawRectangleRounded(rect, ExtRectangle.GetRoundnessForRadius(rect, 4), 12, colour);
    }
}
