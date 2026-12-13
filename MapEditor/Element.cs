namespace Compass.MapEditor;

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

    public bool TryGetAttribute<Type>(string name, out Type obj)
    {
        object? existingAttribute = Attributes.FirstOrDefault(attr => attr.Key == name).Value;
        if (existingAttribute != null && existingAttribute is Type)
        {
            obj = (Type)existingAttribute;
            return true;
        }

        obj = default(Type);
        return false;
    }

    public Element CreateChild(string name)
    {
        Element child = new() { __name = name };
        __children.Add(child);
        return child;
    }
}
#pragma warning enable
