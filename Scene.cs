using System.Numerics;
using Compass.UI;
using Raylib_cs;

namespace Compass;

public abstract class Scene
{
    public Tab Tab;
    public abstract void Update();
    public abstract void Render();
    public abstract void SetTabLabel();
    public abstract void Destroy();

    public static readonly Color Background = new(22, 22, 27);
    public static Shader BackgroundShader;
    public static int ZoomLoc;
    public static int CameraPositionLoc;
    public static int TimeLoc;

    public Scene(Tab tab)
    {
        Tab = tab;
        tab.Scene = this;
    }

    public static void LoadBGShader() =>
        BackgroundShader = Raylib.LoadShader(null, Path.Combine(AppContext.BaseDirectory, "resources", "bg.fs"));

    public static void GetShaderUniforms()
    {
        // Ideally these should be set beforehand. They're not going to ever change, right? (clueless)
        ZoomLoc = Raylib.GetShaderLocation(BackgroundShader, "zoom");
        CameraPositionLoc = Raylib.GetShaderLocation(BackgroundShader, "cameraPosition");
        TimeLoc = Raylib.GetShaderLocation(BackgroundShader, "time");
    }

    private const float DefaultShaderZoom = 3f;
    private static readonly Vector2 DefaultShaderCamPos = Vector2.Zero;
    public static void SetUniformsToDefault()
    {
        Raylib.SetShaderValue(BackgroundShader, ZoomLoc, DefaultShaderZoom, ShaderUniformDataType.Float);
        Raylib.SetShaderValue(BackgroundShader, CameraPositionLoc, DefaultShaderCamPos, ShaderUniformDataType.Vec2);
        Raylib.SetShaderValue(BackgroundShader, TimeLoc, Raylib.GetTime(), ShaderUniformDataType.Float);
    }

    public static void DrawDefaultBG()
    {
        Raylib.BeginShaderMode(BackgroundShader);
        Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), Background);
        Raylib.EndShaderMode();
    }
}
