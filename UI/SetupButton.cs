using Raylib_cs;
using Compass.Math;
using System.Numerics;
using NativeFileDialogSharp;
using Compass.Config;

namespace Compass.UI;

public class SetupButton : Button
{
    private const string Text = "Select Folder";
    private bool Hovering = false;
    private Task? OpenFolderDialog;
    public SetupButton()
    {
        Scale.X = 150;
        Scale.Y = 40;
    }

    public override void Update()
    {
        base.Update();

        Position.X = (Raylib.GetScreenWidth() - Scale.X) / 2f;
        Position.Y = Raylib.GetScreenHeight() - Scale.Y - 48;

        Hovering = IsHovering(MakeRectangle());

        if (Hovering)
            Input.SetMouseCursor(MouseCursor.PointingHand);

        if (IsClicked(MakeRectangle()) && OpenFolderDialog == null)
            OpenFolderDialog = Task.Run(() => SearchForCeleste());
    }

    private async Task SearchForCeleste()
    {
        DialogResult result = Dialog.FolderPicker();
        if (!result.IsOk)
        {
            OpenFolderDialog = null;
            return;
        }

        EditorConfig.Instance?.CelesteRoot = result.Path;
        OpenFolderDialog = null;
    }

    public override void Render()
    {
        Color baseColour = Hovering ? Color.White : SurfaceColour;
        Color outlineColour = Hovering ? Color.White : OutlineColour;
        Color textColour = Hovering ? Color.Black : Color.White;

        Rectangle rect = MakeRectangle();

        Raylib.DrawRectangleRounded(rect, ExtRectangle.GetRoundnessForRadius(rect, 6), 8, baseColour);
        Raylib.DrawRectangleRoundedLines(rect, ExtRectangle.GetRoundnessForRadius(rect, 6), 8, outlineColour);

        Vector2 textDimensions = Raylib.MeasureTextEx(Program.Font, Text, Program.FontSize, Program.FontSpacing);
        Vector2 textPosition = Position;

        textPosition += (Scale - textDimensions) / 2f;

        Raylib.DrawTextEx(Program.Font, Text, textPosition, Program.FontSize, Program.FontSpacing, textColour);
        base.Render();
    }
}
