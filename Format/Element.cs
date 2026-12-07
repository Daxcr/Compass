namespace Compass.Format;

#pragma warning disable
public class Element
{
    public string? __name { get; set; }
    public List<Element> __children { get; set; } = [];
    public Dictionary<string, object> Attributes { get; set; } = [];

    public Element GetOrCreateChild(string name)
    {
        Element? existingChild = __children.FirstOrDefault(child => child.__name == name);
        if (existingChild != null)
            return existingChild;

        Element child = new() { __name = name };
        __children.Add(child);
        return child;
    }
}
#pragma warning enable
