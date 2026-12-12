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

    public static void BuildGreeter()
    {
        GreeterText greeter = new();

        Interactive.Root = greeter;
    }

    public static void BuildSetup()
    {
        SetupText setup = new();

        Interactive.Root = setup;
    }
}
