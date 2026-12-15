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

    public EditHistory History = new();
    public bool HasUnsavedChanges =>
        History.IsDirty;

    public static readonly Color Background = new(24, 24, 30);
    public static Shader BackgroundShader;
    public static int ZoomLoc;
    public static int CameraPositionLoc;
    public static int TimeLoc;

    public Scene(Tab tab)
    {
        Tab = tab;
        tab.Scene = this;
    }

    public void UpdateDefaultKeybinds()
    {
        if (Raylib.IsKeyDown(KeyboardKey.LeftControl))
            CtrlCommands();
    }

    private void CtrlCommands()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Z))
        {
            if (!History.CanUndo)
                Toast.CreateToast(Toast.ToastType.Bad, "End of history");
            else
                History.Undo();
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Y))
        {
            if (!History.CanRedo)
                Toast.CreateToast(Toast.ToastType.Bad, "Beginning of history");
            else
                History.Redo();
        }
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
