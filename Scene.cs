using Raylib_cs;
using Compass.Format;
using Compass.Format.Virtual;
using Compass.MapEditor;
using System.Numerics;

namespace Compass;

public class Scene
{
    public CompassMetadata? CompassMetadata;
    public EverestMeta? EverestMeta;
    public CameraWrapper CameraWrapper = new();
    public Root? Map;
    public List<Room> Rooms = new();
    public List<Room> ActiveRooms = new();
    public const int FontSize = 16;
    public const int LargeFontSize = 64;

    public static readonly Font Font = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Arvo-Regular.ttf"), FontSize, null, 0);
    public static readonly Font LargeFont = Raylib.LoadFontEx(Path.Combine(AppContext.BaseDirectory, "resources", "Arvo-Regular.ttf"), LargeFontSize, null, 0);

    public static readonly Shader BackgroundShader = Raylib.LoadShader(null, Path.Combine(AppContext.BaseDirectory, "resources", "bg.fs"));
    public static int ZoomLoc;
    public static int CameraPositionLoc;

    public Scene()
    {
        // Ideally these should be set beforehand. They're not going to ever change, right? (clueless)
        ZoomLoc = Raylib.GetShaderLocation(BackgroundShader, "zoom");
        CameraPositionLoc = Raylib.GetShaderLocation(BackgroundShader, "cameraPosition");

        Map = MapSerialiser.DeserialiseFile("TestData/1-ForsakenCity.bin"); // Temporary, for testing

        foreach (Element child in Map.__children)
            Console.WriteLine(child.__name);

        GetEmbeddedMetadata();
        CreateRooms();

        MapSerialiser.SerialiseFile(Map, "TestData/1-ForsakenCity.bin");
    }
    private void GetEmbeddedMetadata()
    {
        Element? compassMetaElement = Map?.GetOrCreateChild("CompassEditor");
        if (compassMetaElement != null)
            CompassMetadata = new CompassMetadata() { Self = compassMetaElement };

        Element? everestMetaElement = Map?.GetOrCreateChild("meta");
        if (everestMetaElement != null)
            EverestMeta = new EverestMeta() { Self = everestMetaElement };
    }
    public void Tick()
    {
        CameraWrapper.Update(this);

        UpdateRooms();

        UpdateUniforms();

        Raylib.ClearBackground(Color.Black); // In case I ever add custom shader backgrounds
        Raylib.BeginShaderMode(BackgroundShader);
        Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), new Color(24, 25, 29));
        Raylib.EndShaderMode();

        Raylib.BeginMode2D(CameraWrapper.Camera);

        DrawRooms();

        Raylib.EndMode2D();
    }

    private void UpdateRooms()
    {
        foreach (Room room in Rooms)
            room.Update();
    }

    private void UpdateUniforms()
    {
        Vector2 bottomLeftWorldPosition = Raylib.GetScreenToWorld2D(new Vector2(0, Raylib.GetScreenHeight()), CameraWrapper.Camera);

        Raylib.SetShaderValue(BackgroundShader, ZoomLoc, CameraWrapper.Camera.Zoom, ShaderUniformDataType.Float);
        Raylib.SetShaderValue(BackgroundShader, CameraPositionLoc, bottomLeftWorldPosition, ShaderUniformDataType.Vec2);
    }

    private void DrawRooms()
    {
        foreach (Room room in Rooms)
        {
            // Selected rooms shouldn't be culled imo, otherwise their handles could disappear early when panned offscreen
            if (!room.Selected && !Raylib.CheckCollisionRecs(room.Bounds, GetVisibleArea()))
                continue;

            room.Render();
        }

        foreach (Room room in Rooms)
        {
            if (!room.Selected || ActiveRooms.Count != 1)
                continue;

            room.DrawHandles();
        }
    }

    public Rectangle GetVisibleArea()
    {
        Vector2 visibleTopLeft = Raylib.GetScreenToWorld2D(Vector2.Zero, CameraWrapper.Camera);
        Vector2 visibleBottomRight = Raylib.GetScreenToWorld2D(new Vector2(Raylib.GetScreenWidth(), Raylib.GetScreenHeight()), CameraWrapper.Camera);

        return new(
            visibleTopLeft.X,
            visibleTopLeft.Y,
            visibleBottomRight.X - visibleTopLeft.X,
            visibleBottomRight.Y - visibleTopLeft.Y
        );
    }

    private void CreateRooms()
    {
        foreach (Element room in Map!.__children.First(child => child.__name == "levels").__children ?? [])
        {
            Room roomObject = new()
            {
                Position = new Vector2(Convert.ToSingle(room.Attributes["x"]), Convert.ToSingle(room.Attributes["y"])),
                Dimensions = new Vector2(Convert.ToSingle(room.Attributes["width"]), Convert.ToSingle(room.Attributes["height"])),
                Self = room,
                Filler = false,
                Name = (string)room.Attributes["name"],
                Parent = this
            };
            Rooms.Add(roomObject);

            roomObject.Create();
        }

        Element fillerelement = Map.__children.FirstOrDefault(child => child.__name == "Filler") ?? new();
        foreach (Element room in fillerelement.__children)
        {
            Room roomObject = new()
            {
                Position = new Vector2(Convert.ToSingle(room.Attributes["x"]), Convert.ToSingle(room.Attributes["y"])) * 8,
                Dimensions = new Vector2(Convert.ToSingle(room.Attributes["w"]), Convert.ToSingle(room.Attributes["h"])) * 8,
                Self = room,
                Filler = true,
                Name = "Filler",
                Parent = this
            };
            Rooms.Add(roomObject);

            roomObject.Create();
        }
    }
}
