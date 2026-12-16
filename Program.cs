using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using System.Runtime;
using Compass.Config;
using Compass.MapEditor;
using Compass.UI;
using Compass.Windows;
using NativeFileDialogSharp;
using Raylib_cs;

namespace Compass;

public static class Program
{
    public static readonly string Version = Assembly.GetExecutingAssembly()
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
        .InformationalVersion ?? "0.0.0";

    public const int SmallFontSize = 8;
    public const int FontSize = 16;
    public const int LargeFontSize = 64;
    public const float FontSpacing = 0.35f;

    public static Font SmallFont;
    public static Font Font;
    public static Font LargeFont;

    public static List<Tab> Tabs = new();
    public static int SelectedTab = 0;

    public static bool FirstTimeUser = false;

    public static void Main(string[] args)
    {
        string data;

        string configPath = Path.Combine(AppContext.BaseDirectory, ".config.jsonc");

        FirstTimeUser = !File.Exists(configPath);
        if (!FirstTimeUser)
            data = File.ReadAllText(configPath);
        else
            data = "{}";

        EditorConfig.Reload(data);

        // Dimensions of the greeter
        const int ScreenWidth = 700;
        const int ScreenHeight = 500;

        CreateWindow(ScreenWidth, ScreenHeight);

        if (FirstTimeUser)
        {
            UIBuild.BuildSetup();
            RunSetup();
            EditorConfig.Instance?.Write();
        }

        UIBuild.BuildGreeter();
        RunGreeter();

        // Be a tidy kiwi
        Raylib.UnloadFont(Font);
        Raylib.UnloadFont(LargeFont);

        Raylib.CloseWindow();

        CreateWindow(1280, 720, true);

        unsafe { WindowBehaviour.Install((nint)Raylib.GetWindowHandle()); }

        if (!IsHypr())
            Raylib.MaximizeWindow();

        UIBuild.BuildEssentials();
        Run();
    }

    private static void CreateWindow(int width, int height, bool resizeable = false)
    {
        if (resizeable)
            Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.UndecoratedWindow | ConfigFlags.ResizableWindow);
        else
            Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.UndecoratedWindow);
        Raylib.InitWindow(width, height, "Compass Editor");
        Raylib.SetTargetFPS(-1);
        Raylib.SetExitKey(KeyboardKey.Null);
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);

        Scene.LoadBGShader();

        WindowBehaviour.EnableRoundedCorners();

        SmallFont = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Lexend-Regular.ttf"), SmallFontSize, null, 0);
        Font = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Lexend-Regular.ttf"), FontSize, null, 0);
        LargeFont = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Lexend-Regular.ttf"), LargeFontSize, null, 0);

        Raylib.SetTextureFilter(Font.Texture, TextureFilter.Bilinear);
        Raylib.SetTextureFilter(LargeFont.Texture, TextureFilter.Bilinear);
    }

    public static void RunSetup()
    {
        Scene.GetShaderUniforms();

        while (EditorConfig.Instance?.CelesteRoot == null)
        {
            Input.Reset();

            Interactive.Root?.Update();
            Raylib.BeginDrawing();

            Scene.SetUniformsToDefault();
            Scene.DrawDefaultBG();

            Interactive.Root?.Render();

            SetToastPositionToCorner();

            Toast.UpdateToasts();
            Toast.RenderToasts();

            Raylib.EndDrawing();

            Input.ApplyMouseCursor();
        }
    }

    private static void SetToastPositionToCorner()
    {
        Vector2 toastPos = new();
        toastPos.Y = Raylib.GetScreenHeight() - 6;
        toastPos.X = 6;
        Toast.ToastPosition = toastPos;
    }

    public static Task? LoadingTask;
    public static void RunGreeter()
    {
        SetToastPositionToCorner(); // Set the toast position early since AssetLoader can make toasts
        LoadingTask = Task.Run(() => AssetLoader.LoadEverything());

        Scene.GetShaderUniforms();
        while (LoadingTask is { IsCompleted: false })
        {
            Input.Reset();

            Interactive.Root?.Update();
            Raylib.BeginDrawing();

            Scene.SetUniformsToDefault();
            Scene.DrawDefaultBG();

            Interactive.Root?.Render();
            DrawBusy(0);

            Toast.UpdateToasts();
            Toast.RenderToasts();

            Raylib.EndDrawing();

            Input.ApplyMouseCursor();
        }
    }

    public static void Run()
    {
        Scene.GetShaderUniforms();
        while (!Raylib.WindowShouldClose())
        {
            if (!IsHypr())
                UpdateWindowResize();

            Input.Reset();

            // Mostly temporary, will clean up later

            if (Raylib.IsKeyPressed(KeyboardKey.O) && Raylib.IsKeyDown(KeyboardKey.LeftControl))
                OpenFile();

            if (Raylib.IsKeyPressed(KeyboardKey.W) && Raylib.IsKeyDown(KeyboardKey.LeftControl))
            {
                Tab tab = Tabs[SelectedTab];
                tab.Scene?.Destroy();
                tab.Parent?.Children.Remove(Tabs[SelectedTab]);

                Tabs.Remove(tab);

                GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
                GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
            }

            if (Raylib.IsKeyPressed(KeyboardKey.F5) && Raylib.IsKeyDown(KeyboardKey.LeftControl))
            {
                string executable = Environment.ProcessPath!;
                Process.Start(new ProcessStartInfo(executable) { UseShellExecute = true });
                Environment.Exit(0);
            }

            if (Tabs.Count == 0)
            {
                Tab tab = TabBar.Instance!.NewTab();
                BlankScene scene = new(tab);
                Tabs.Add(tab);
            }

            if (Tabs.Count <= SelectedTab)
                SelectedTab = 0; // fallback, in case something goes horribly wrong! (blame Dax's shoddy programming)

            Interactive.Root?.Update();
            Scene.SetUniformsToDefault();
            Tabs[SelectedTab].UpdateScene();
            Raylib.BeginDrawing();

            Tabs[SelectedTab].RenderScene();
            Interactive.Root?.Render();

            SetToastPositionToSidebar();

            Toast.UpdateToasts();
            Toast.RenderToasts();

#if DEBUG
            int fpsPadding = 6;
            Raylib.DrawFPS(SideBar.BarWidth + ActionBar.BarWidth + fpsPadding, TabBar.BarHeight + TabBar.BarPadding + fpsPadding);
#endif
            Raylib.EndDrawing();

            Input.ApplyMouseCursor();
        }
    }

    private static void SetToastPositionToSidebar()
    {
        Vector2 toastPos = new();
        toastPos.Y = Raylib.GetScreenHeight() - 6;
        toastPos.X = 6 + SideBar.BarWidth + ActionBar.BarWidth;
        Toast.ToastPosition = toastPos;
    }

    private static void OpenFile()
    {
        DialogResult result = Dialog.FileOpen();
        if (!result.IsOk)
            return;

        string path = result.Path;

        Tab tab = TabBar.Instance!.NewTab();
        new MapScene(tab, path);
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
        if (Raylib.IsWindowMaximized())
            return; // The window would be scaleable even in fullscreen otherwise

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

    public static void DrawBusy(int y)
    {
        float amplitude = 0.4f;
        float widthMultiplier = (1 - amplitude) + (float.Sin((float)Raylib.GetTime()) * amplitude);

        Rectangle line = new()
        {
            X = (float)(Raylib.GetTime() * Raylib.GetScreenWidth() % Raylib.GetScreenWidth() * 2) - Raylib.GetScreenWidth(),
            Y = y,
            Width = Raylib.GetScreenWidth() * widthMultiplier,
            Height = 3
        };
        Raylib.DrawRectangleRec(line, new Color(30, 191, 255));
    }
}
