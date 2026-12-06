using Raylib_cs;
using Compass.Format;
using Compass.Format.Virtual;
using Compass.MapEditor;
using System.Numerics;

namespace Compass;

public class Scene
{
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;

    public CameraWrapper CameraWrapper = new();
    public Root? Map;
    public List<Room> Rooms = new();
    public List<Room> ActiveRooms = new();
    public const int FontSize = 16;
    public const int LargeFontSize = 56;

    public static readonly Font Font = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Arvo-Regular.ttf"), FontSize, null, 0);
    public static readonly Font LargeFont = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Arvo-Regular.ttf"), LargeFontSize, null, 0);

    public static readonly Shader BackgroundShader = Raylib.LoadShader(null, Path.Combine(AppContext.BaseDirectory, "resources", "bg.fs"));
    public static int ZoomLoc;
    public static int CameraPositionLoc;
    public void Loop()
    {
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint);
        Raylib.InitWindow(ScreenWidth, ScreenHeight, "Compass Editor");
        Raylib.SetTargetFPS(-1);
        Raylib.SetExitKey(KeyboardKey.Null);
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);

        // Ideally these should be set beforehand. They're not going to ever change, right? (clueless)
        ZoomLoc = Raylib.GetShaderLocation(BackgroundShader, "zoom");
        CameraPositionLoc = Raylib.GetShaderLocation(BackgroundShader, "cameraPosition");

        Map = MapSerialiser.DeserialiseFile("ZZ-HeartSide.bin"); // Temporary, for testing

        CreateRooms();

        while (!Raylib.WindowShouldClose())
        {
            CameraWrapper.Update(this);

            foreach (Room room in Rooms)
                room.Update(this);

            UpdateUniforms();

            Raylib.BeginDrawing();
            Raylib.BeginShaderMode(BackgroundShader);
            Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), new Color(32, 32, 32));
            Raylib.EndShaderMode();

            Raylib.BeginMode2D(CameraWrapper.Camera);

            DrawRooms();

            Raylib.EndMode2D();
            Raylib.EndDrawing();
        }
    }

    private void UpdateUniforms()
    {
        Vector2 bottomLeftWorldPosition = Raylib.GetScreenToWorld2D(new Vector2(0, Raylib.GetScreenHeight()), CameraWrapper.Camera);

        Raylib.SetShaderValue(BackgroundShader, ZoomLoc, CameraWrapper.Camera.Zoom, ShaderUniformDataType.Float);
        Raylib.SetShaderValue(BackgroundShader, CameraPositionLoc, bottomLeftWorldPosition, ShaderUniformDataType.Vec2);
    }

    private void DrawRooms()
    {
        Vector2 visibleTopLeft = Raylib.GetScreenToWorld2D(Vector2.Zero, CameraWrapper.Camera);
        Vector2 visibleBottomRight = Raylib.GetScreenToWorld2D(new Vector2(Raylib.GetScreenWidth(), Raylib.GetScreenHeight()), CameraWrapper.Camera);

        Rectangle visibleArea = new(
            visibleTopLeft.X,
            visibleTopLeft.Y,
            visibleBottomRight.X - visibleTopLeft.X,
            visibleBottomRight.Y - visibleTopLeft.Y
        );

        foreach (Room room in Rooms)
        {
            // Selected rooms shouldn't be culled imo, otherwise their handles could disappear early when panned offscreen
            if (!room.Selected && !Raylib.CheckCollisionRecs(room.Bounds, visibleArea))
                continue;

            room.Render(this);
        }
    }

    private void CreateRooms()
    {
        foreach (Element room in Map!.__children.First(child => child.__name == "levels").__children)
        {
            Room roomObject = new()
            {
                Position = new Vector2(Convert.ToSingle(room.Attributes["x"]), Convert.ToSingle(room.Attributes["y"])),
                Dimensions = new Vector2(Convert.ToSingle(room.Attributes["width"]), Convert.ToSingle(room.Attributes["height"])),
                Self = room,
                Filler = false,
                Name = (string)room.Attributes["name"]
            };
            Rooms.Add(roomObject);

            roomObject.Create(this);
        }

        foreach (Element room in Map.__children.First(child => child.__name == "Filler").__children)
        {
            Room roomObject = new()
            {
                Position = new Vector2(Convert.ToSingle(room.Attributes["x"]), Convert.ToSingle(room.Attributes["y"])) * 8,
                Dimensions = new Vector2(Convert.ToSingle(room.Attributes["w"]), Convert.ToSingle(room.Attributes["h"])) * 8,
                Self = room,
                Filler = true,
                Name = "Filler"
            };
            Rooms.Add(roomObject);

            roomObject.Create(this);
        }
    }
}
