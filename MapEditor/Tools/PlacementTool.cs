namespace Compass.MapEditor.Tools;

public class PlacementTool : Tool
{
    public override string Name => "Placement";
    public override bool HandlesSelection => true;

    public override List<ToolChoice> GetChoices() =>
        new();

    public override void SetChoice(string ID) { }

    public override bool IsActiveID(string ID) => false;
}
