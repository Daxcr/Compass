namespace Compass.MapEditor.Tools;

public class SelectTool : Tool
{
    public override string Name => "Select";
    public override bool HandlesSelection => true;

    public override List<ToolChoice> GetChoices() =>
        new();

    public override void SetChoice(string ID) { }
    public override bool IsActiveID(string ID) => false;
}
