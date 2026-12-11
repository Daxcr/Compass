using Compass.UI;
using Raylib_cs;

namespace Compass;

public abstract class Scene
{
    public Tab? Tab;
    public abstract void Update();
    public abstract void Render();
    public abstract void SetTabLabel();

    public static readonly Color Background = new(22, 22, 27);
    public static readonly Shader BackgroundShader = Raylib.LoadShader(null, Path.Combine(AppContext.BaseDirectory, "resources", "bg.fs"));
    public static int ZoomLoc;
    public static int CameraPositionLoc;
    public static int TimeLoc;

    public Scene()
    {
        // Ideally these should be set beforehand. They're not going to ever change, right? (clueless)
        ZoomLoc = Raylib.GetShaderLocation(BackgroundShader, "zoom");
        CameraPositionLoc = Raylib.GetShaderLocation(BackgroundShader, "cameraPosition");
        TimeLoc = Raylib.GetShaderLocation(BackgroundShader, "time");
    }

    public void DrawDefaultBG()
    {
        Raylib.BeginShaderMode(BackgroundShader);
        Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), Background);
        Raylib.EndShaderMode();
    }
}
