using Compass.Config;
using Compass.Format;
using Compass.MapEditor;
using Compass.UI;
using NativeFileDialogSharp;
using Raylib_cs;

namespace Compass;

public class Bootstrap
{
    public static Bootstrap? Instance { get; private set; }
    public const int FontSize = 15;
    public const int LargeFontSize = 64;

    public static Font Font;
    public static Font LargeFont;

    public List<Tab> Tabs = new();
    public int SelectedTab = 0;

    public Bootstrap()
    {
        Instance = this;

        string data = File.ReadAllText(".config.jsonc");
        EditorConfig.Reload(data);

        const int ScreenWidth = 1280;
        const int ScreenHeight = 720;

        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint);
        Raylib.InitWindow(ScreenWidth, ScreenHeight, "Compass Editor");
        Raylib.SetTargetFPS(-1);
        Raylib.SetExitKey(KeyboardKey.Null);
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);

        Font = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Arvo-Regular.ttf"), FontSize, null, 0);
        LargeFont = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Arvo-Regular.ttf"), LargeFontSize, null, 0);

        AssetLoader.LoadVanillaAssets(EditorConfig.Instance!.CelesteRoot!);
        AssetLoader.LoadLoennBase();

        UIBuild.BuildEssentials();
    }

    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            if (Raylib.IsKeyPressed(KeyboardKey.O))
                OpenFile();

            if (Tabs.Count == 0)
            {
                BlankScene scene = new();
                Tab tab = TabBar.Instance!.NewTab(scene);
                Tabs.Add(tab);
            }

            if (Tabs.Count <= SelectedTab)
                SelectedTab = 0; // fallback, in case something goes horribly wrong! (blame Dax's shoddy programming)

            Interactive.Root?.Update();
            Tabs[SelectedTab].UpdateScene();

            Raylib.BeginDrawing();

            Tabs[SelectedTab].RenderScene();
            Interactive.Root?.Render();

#if DEBUG
            Raylib.DrawFPS(SideBar.BarWidth + 6, TabBar.BarHeight + 6);
#endif
            Raylib.EndDrawing();
        }
    }

    private void OpenFile()
    {
        DialogResult result = Dialog.FileOpen();
        if (!result.IsOk)
            return;

        string path = result.Path;

        MapScene mapScene = new(path);
        Tab tab = TabBar.Instance!.NewTab(mapScene);
        Tabs.Add(tab);
    }
}
