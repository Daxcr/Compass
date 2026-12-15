namespace Compass.MapEditor.Tools;

public record struct ToolChoice(string Name, string ID);

public abstract class Tool
{
    public required MapScene Scene;
    public abstract string Name { get; }
    public abstract List<ToolChoice> GetChoices();
    public abstract void SetChoice(string ID);
    public abstract bool IsActiveID(string ID);
    public virtual IEnumerable<OptionGroup> OptionGroups => [];
    public string SearchQuery = string.Empty;
    public float ScrollHeight = 0f;
    public virtual void Update() { }
    public virtual void RenderPreview() { }
    public virtual void OnActivated() { }
    public virtual void OnDeactivated() { }
    public virtual bool HandlesSelection => false;
}
