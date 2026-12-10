using System.Numerics;

namespace Compass.UI;

public static class UIBuild
{
    public static void BuildEssentials()
    {
        TabBar tabBar = new();
        SideBar sideBar = new();

        tabBar.Children.Add(sideBar);
        Interactive.Root = tabBar;
    }
}
