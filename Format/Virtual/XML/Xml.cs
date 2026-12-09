using System.Xml.Linq;

namespace Compass.Format.Virtual.XML;

public abstract class Xml
{
    public string Data { get; set
        {
            field = value;
            XElement = XElement.Parse(value);
        }
    } = string.Empty;
    public XElement? XElement;
}
