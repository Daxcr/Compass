using System.Numerics;
using System.Runtime.InteropServices;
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

        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint | ConfigFlags.UndecoratedWindow);
        Raylib.InitWindow(ScreenWidth, ScreenHeight, "Compass Editor");
        Raylib.SetTargetFPS(-1);
        Raylib.SetExitKey(KeyboardKey.Null);
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);

        EnableRoundedCorners();

        Font = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Lexend-Regular.ttf"), FontSize, null, 0);
        LargeFont = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Lexend-Regular.ttf"), LargeFontSize, null, 0);

        AssetLoader.LoadVanillaAssets(EditorConfig.Instance!.CelesteRoot!);
        AssetLoader.LoadLoennBase();

        UIBuild.BuildEssentials();
    }

    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            UpdateWindowResize();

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
            Raylib.DrawFPS(SideBar.BarWidth + 6, TabBar.BarHeight + TabBar.BarPadding + 6);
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

        SelectedTab = Tabs.IndexOf(tab);
    }

    public static bool IsHypr()
    {
        string? instanceSignature = Environment.GetEnvironmentVariable("HYPRLAND_INSTANCE_SIGNATURE");
        return !string.IsNullOrEmpty(instanceSignature);
    }

    private const int ResizeBorderSize = 8;
    private const int MinimumWindowWidth = 320;
    private const int MinimumWindowHeight = 240;

    private static bool IsResizingWidth;
    private static bool IsResizingHeight;
    private static bool IsResizingLeft;
    private static bool IsResizingTop;
    private static Vector2 LastResizeMousePosition;

    private static void UpdateWindowResize()
    {
        Vector2 mousePosition = Raylib.GetMousePosition();
        int screenWidth = Raylib.GetScreenWidth();
        int screenHeight = Raylib.GetScreenHeight();

        bool isOverLeftEdge = mousePosition.X < ResizeBorderSize;
        bool isOverTopEdge = mousePosition.Y < ResizeBorderSize;
        bool isOverRightEdge = mousePosition.X >= screenWidth - ResizeBorderSize;
        bool isOverBottomEdge = mousePosition.Y >= screenHeight - ResizeBorderSize;

        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            IsResizingLeft = isOverLeftEdge;
            IsResizingTop = isOverTopEdge;
            IsResizingWidth = isOverLeftEdge || isOverRightEdge;
            IsResizingHeight = isOverTopEdge || isOverBottomEdge;
            LastResizeMousePosition = mousePosition;
        }

        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        {
            IsResizingWidth = false;
            IsResizingHeight = false;
        }

        if (!IsResizingWidth && !IsResizingHeight)
        {
            UpdateResizeCursor(
                isOverLeftEdge || isOverRightEdge,
                isOverTopEdge || isOverBottomEdge,
                isOverLeftEdge != isOverTopEdge);
            return;
        }

        // The position is stale after the window moves, until the mouse moves again
        if (mousePosition == LastResizeMousePosition)
            return;

        LastResizeMousePosition = mousePosition;
        ResizeWindow(mousePosition);
    }

    private static void ResizeWindow(Vector2 mousePosition)
    {
        int screenWidth = Raylib.GetScreenWidth();
        int screenHeight = Raylib.GetScreenHeight();
        int newWidth = screenWidth;
        int newHeight = screenHeight;

        if (IsResizingWidth)
        {
            float requestedWidth = IsResizingLeft ? screenWidth - mousePosition.X : mousePosition.X;
            newWidth = System.Math.Max((int)requestedWidth, MinimumWindowWidth);
        }

        if (IsResizingHeight)
        {
            float requestedHeight = IsResizingTop ? screenHeight - mousePosition.Y : mousePosition.Y;
            newHeight = System.Math.Max((int)requestedHeight, MinimumWindowHeight);
        }

        if (IsResizingLeft || IsResizingTop)
        {
            Vector2 windowPosition = Raylib.GetWindowPosition();
            int newX = (int)windowPosition.X + (IsResizingLeft ? screenWidth - newWidth : 0);
            int newY = (int)windowPosition.Y + (IsResizingTop ? screenHeight - newHeight : 0);
            Raylib.SetWindowPosition(newX, newY);
        }

        Raylib.SetWindowSize(newWidth, newHeight);
    }

    private static void UpdateResizeCursor(bool isHorizontal, bool isVertical, bool isRisingDiagonal)
    {
        MouseCursor cursor = (isHorizontal, isVertical) switch
        {
            (true, true) => isRisingDiagonal ? MouseCursor.ResizeNesw : MouseCursor.ResizeNwse,
            (true, false) => MouseCursor.ResizeEw,
            (false, true) => MouseCursor.ResizeNs,
            _ => MouseCursor.Default,
        };

        Raylib.SetMouseCursor(cursor);
    }

    private const int DwmWindowCornerPreferenceAttribute = 33;
    private const int DwmRoundCornerPreference = 2;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(nint windowHandle, int attribute, ref int attributeValue, int attributeSize);

    private static unsafe void EnableRoundedCorners()
    {
        // Older Windows versions do not support it
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
        {
            return;
        }

        nint windowHandle = (nint)Raylib.GetWindowHandle();
        int cornerPreference = DwmRoundCornerPreference;

        _ = DwmSetWindowAttribute(windowHandle, DwmWindowCornerPreferenceAttribute, ref cornerPreference, sizeof(int));
    }
}
