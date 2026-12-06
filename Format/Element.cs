namespace Compass.Format;

#pragma warning disable
public class Element
{
    public string? __name { get; set; }
    public List<Element> __children { get; set; } = [];
    public Dictionary<string, object> Attributes { get; set; } = [];
}
#pragma warning enable
