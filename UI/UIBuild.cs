using System.Numerics;

namespace Compass.UI;

public static class UIBuild
{
    public static Interactive BuildEssentials()
    {
        Container root = new() { Scale = new Vector2(-1, 60) };
        return root;
    }
}
