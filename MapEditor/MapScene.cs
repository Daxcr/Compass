using Raylib_cs;
using Compass.Format;
using Compass.Format.Virtual;
using Compass.Format.Virtual.XML;
using System.Numerics;
using Compass.Config;
using Compass.MapEditor.UI;
using Compass.UI;

namespace Compass.MapEditor;

public class MapScene : Scene
{
    public ObjectSelector ObjectSelector = new();
    public CompassMetadata? CompassMetadata;
    public EverestMeta? EverestMeta;
    public CameraWrapper CameraWrapper = new();
    public Root? Map;
    public List<Room> Rooms = new();
    public List<Room> ActiveRooms = new();
    public MapXmls MapXmls;

    public MapScene(string path)
    {
        Map = MapSerialiser.DeserialiseFile(path); // Temporary, for testing

        foreach (Element child in Map.__children)
            Console.WriteLine(child.__name);

        MapXmls = new(EditorConfig.Instance!.CelesteRoot!);

        GetEmbeddedMetadata();
        CreateRooms();
    }
    public override void SetTabLabel() =>
        Tab?.TabLabel = Path.GetFileName(Map?.Path) ?? "Map";
    private void GetEmbeddedMetadata()
    {
        Element? compassMetaElement = Map?.GetOrCreateChild("CompassEditor");
        if (compassMetaElement != null)
        {
            CompassMetadata = new CompassMetadata() { Self = compassMetaElement, Parent = this };
            CompassMetadata.Create();
        }

        Element? everestMetaElement = Map?.GetOrCreateChild("meta");
        if (everestMetaElement != null)
            EverestMeta = new EverestMeta() { Self = everestMetaElement };
    }
    public override void Update()
    {
        ObjectSelector.Update();
        CameraWrapper.Update(this);

        UpdateKeybinds();
        UpdateRooms();

        UpdateUniforms();
    }

    public override void Render()
    {
        Raylib.ClearBackground(Color.Black); // In case I ever add custom shader backgrounds
        DrawDefaultBG();

        Raylib.BeginMode2D(CameraWrapper.Camera);

        DrawRooms();
        CompassMetadata?.DrawComments();

        Raylib.EndMode2D();

        ObjectSelector.Render();
    }

    private void UpdateKeybinds()
    {
        if (Raylib.IsKeyDown(KeyboardKey.LeftAlt) || Raylib.IsKeyDown(KeyboardKey.RightAlt))
        {
            if (Raylib.IsKeyPressed(KeyboardKey.C))
            {
                Vector2 mouseScreenPosition = Raylib.GetMousePosition();
                Vector2 mouseWorldPosition = Raylib.GetScreenToWorld2D(mouseScreenPosition, CameraWrapper.Camera);
                CompassMetadata?.CreateComment(mouseWorldPosition, "Hello!");
            }
        }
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
        // Raylib.GetTime() outputs a double, so we need to convert it to a float to prevent the shader from freaking out
        Raylib.SetShaderValue(BackgroundShader, TimeLoc, (float)Raylib.GetTime(), ShaderUniformDataType.Float);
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
