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

    public void Loop()
    {
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint);
        Raylib.InitWindow(ScreenWidth, ScreenHeight, "Compass Editor");
        Raylib.SetTargetFPS(-1);
        Raylib.SetExitKey(KeyboardKey.Null);
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);

        Map = MapSerialiser.DeserialiseFile("1-ForsakenCity.bin");

        CreateRooms();

        while (!Raylib.WindowShouldClose())
        {
            CameraWrapper.Update(this);

            foreach (Room room in Rooms)
                room.Update(this);

            Raylib.BeginDrawing();
            Raylib.BeginMode2D(CameraWrapper.Camera);
            Raylib.ClearBackground(new Color(32, 32, 32));

            foreach (Room room in Rooms)
                room.Render(this);

            Raylib.EndMode2D();
            Raylib.EndDrawing();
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
