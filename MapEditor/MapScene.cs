using Raylib_cs;
using System.Numerics;
using Compass.Config;
using Compass.MapEditor.UI;
using Compass.UI;
using Compass.Math;
using Compass.MapEditor.Tools;

namespace Compass.MapEditor;

public class MapScene : Scene
{
    public ToolSelector ToolSelector;
    public CompassMetadata? CompassMetadata;
    public EverestMeta? EverestMeta;
    public TileSettings TileSettings;
    public CameraWrapper CameraWrapper = new();
    public Root? Map;
    public List<Room> Rooms = new();
    public List<Room> ActiveRooms = new();
    public MapXmls? MapXmls;
    public string MapPath;
    public bool FailedToLoad = false;
    public bool IsolateSelectedRooms = false;
    public Tool? ActiveTool;
    public List<Tool> Tools = new();
    public event Action? ActiveToolChanged;
    public bool AllowsSelection =>
        ActiveTool?.HandlesSelection ?? true;

    public bool IsDirty = true;
    public RenderTexture2D? Surface;

    private Task? LoadTask;

    public MapScene(Tab tab, string path) : base(tab)
    {
        MapPath = path;
        SetTabLabel();
        LoadTask = Task.Run(() => Load(path));

        TileSettings = new TileSettings(GetTilesetInfos);

        Tools = ToolRegistry.CreateTools(this);
        ToolSelector = new(this);

        SetActiveTool(Tools[0]);

        History.Changed += OnHistoryChanged;
    }

    private void OnHistoryChanged() =>
        IsDirty = true;

    private async Task Load(string path)
    {
        Tab.Busy = true;
        Toast.CreateToast(Toast.ToastType.Normal, $"Opening: {path}");
        Map = MapSerialiser.DeserialiseFile(path, out var output);

        FailedToLoad = output != MapSerialiser.SerialiserOutput.OK;

        if (!FailedToLoad)
            return;

        switch (output)
        {
            case MapSerialiser.SerialiserOutput.MALFORMED:
                Toast.CreateToast(Toast.ToastType.VeryBad, "Failed to load map: Malformed data");
                break;

            case MapSerialiser.SerialiserOutput.NOT_A_MAP:
                Toast.CreateToast(Toast.ToastType.VeryBad, "Failed to load map: Not a map");
                break;

            default:
                Toast.CreateToast(Toast.ToastType.VeryBad, "Failed to load map");
                break;
        }
    }

    private void FinishLoading()
    {
        if (LoadTask is not { IsCompleted: true })
            return;

        Tab.Busy = false;

        Task completedTask = LoadTask;
        LoadTask = null;

        if (FailedToLoad)
            return;

        completedTask.GetAwaiter().GetResult();

        // Raylib needs these on the main thread because "graphics"
        MapXmls = new(EditorConfig.Instance!.CelesteRoot!);

        TileSettings.RefreshMaterials();
        ToolSelector.Refresh();

        GetEmbeddedMetadata();
        CreateRooms();

        IsDirty = true;
    }
    public override void SetTabLabel() =>
        Tab?.TabLabel = Path.GetFileName(MapPath) ?? "Map";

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
        FinishLoading();

        if (FailedToLoad)
            return;

        ToolSelector.Update();
        CameraWrapper.Update(this);

        UpdateKeybinds();
        UpdateSelectRegion();
        UpdateRooms();

        ActiveTool?.Update();

        UpdateUniforms();
        EnsureSurfaceCreated();
    }

    private void EnsureSurfaceCreated()
    {
        if (Surface != null)
            return;

        Surface = RenderTextureFactory.LoadColourOnly(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
    }

    public override void Render()
    {
        Raylib.ClearBackground(Color.Black); // In case I ever add custom shader backgrounds
        DrawDefaultBG();

        if (FailedToLoad)
        {
            DrawErrorText();
            return;
        }

        if (IsDirty)
            Redraw();

        Texture2D surfaceTexture = Surface!.Value.Texture;
        Rectangle flippedSource = new(0, 0, surfaceTexture.Width, -surfaceTexture.Height);
        Raylib.BeginBlendMode(BlendMode.AlphaPremultiply);
        Raylib.DrawTextureRec(surfaceTexture, flippedSource, Vector2.Zero, Color.White);
        Raylib.EndBlendMode();

        Raylib.BeginMode2D(CameraWrapper.Camera);

        ActiveTool?.RenderPreview();
        RenderSelectRegion();
        CompassMetadata?.DrawComments();

        Raylib.EndMode2D();

        ToolSelector.Render();
    }

    private void DrawErrorText()
    {
        Vector2 middle = Raylib.GetScreenCenter();
        middle.X += (SideBar.BarWidth + ActionBar.BarWidth) / 2f;

        Vector2 offset = Raylib.MeasureTextEx(Program.LargeFont, "Failed to load", Program.LargeFontSize, Program.FontSpacing) / 2f;
        middle -= offset;

        Raylib.DrawTextEx(Program.LargeFont, "Failed to load", middle, Program.LargeFontSize, Program.FontSpacing, new Color(150, 150, 150));
    }

    private const int BlendSrcAlpha = 0x0302;
    private const int BlendOneMinusSrcAlpha = 0x0303;
    private const int BlendOne = 1;
    private const int BlendFuncAdd = 0x8006;

    private void Redraw()
    {
        Rlgl.SetBlendFactorsSeparate(
            BlendSrcAlpha, BlendOneMinusSrcAlpha,
            BlendOne, BlendOneMinusSrcAlpha,
            BlendFuncAdd, BlendFuncAdd);

        Raylib.BeginBlendMode(BlendMode.CustomSeparate);

        Raylib.BeginTextureMode(Surface!.Value);
        Raylib.ClearBackground(Color.Blank);

        Raylib.BeginMode2D(CameraWrapper.Camera);
        DrawRooms();
        Raylib.EndMode2D();

        Raylib.EndTextureMode();

        Raylib.EndBlendMode();

        IsDirty = false;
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

        if (Input.IsKeyPressed(KeyboardKey.Tab))
        {
            IsolateSelectedRooms = !IsolateSelectedRooms;
            IsDirty = true;

            if (!IsolateSelectedRooms)
                return;

            if (ActiveRooms.Count == 1)
                Toast.CreateToast(Toast.ToastType.Normal, $"Isolated 1 room");
            else
                Toast.CreateToast(Toast.ToastType.Normal, $"Isolated {ActiveRooms.Count} rooms");
        }
    }

    private bool SelectingRegion = false;
    private bool TrySelectingRegion = false;
    private Vector2 SelectRegionStart;
    private Vector2 SelectRegionEnd;
    private Vector2 SelectScreenRegionStart;
    private void UpdateSelectRegion()
    {
        Vector2 mouseWorldPosition = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), CameraWrapper.Camera);

        if (Input.IsMouseButtonPressed(MouseButton.Left) && !Input.IsMouseButtonDown(MouseButton.Right))
        {
            TrySelectingRegion = true;
            SelectRegionStart = mouseWorldPosition;
            SelectRegionEnd = mouseWorldPosition;
            SelectScreenRegionStart = Raylib.GetMousePosition();
        }

        if (Input.IsMouseButtonDown(MouseButton.Left) &&
            TrySelectingRegion && Vector2.Distance(SelectScreenRegionStart, Raylib.GetMousePosition()) > 12)
        {
            TrySelectingRegion = false;
            SelectingRegion = true;
        }

        if (SelectingRegion)
            SelectRegionEnd = Vector2.Lerp(SelectRegionEnd, mouseWorldPosition, Raylib.GetFrameTime() * 60);

        // Should happen regardless if input is consumed or not
        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
            SelectingRegion = false;
    }

    private void RenderSelectRegion()
    {
        if (!SelectingRegion || !AllowsSelection)
            return;

        float zoom = CameraWrapper.Camera.Zoom;
        float cornerRadius = 5f;
        float lineThickness = 1f;

        Rectangle rect = new()
        {
            X = MathF.Min(SelectRegionStart.X, SelectRegionEnd.X) * zoom,
            Y = MathF.Min(SelectRegionStart.Y, SelectRegionEnd.Y) * zoom,
            Width = MathF.Abs(SelectRegionEnd.X - SelectRegionStart.X) * zoom,
            Height = MathF.Abs(SelectRegionEnd.Y - SelectRegionStart.Y) * zoom
        };

        Rectangle outlineRect = new()
        {
            X = rect.X + lineThickness,
            Y = rect.Y + lineThickness,
            Width = MathF.Max(rect.Width - lineThickness * 2f, 0f),
            Height = MathF.Max(rect.Height - lineThickness * 2f, 0f)
        };

        float fillRoundness = ExtRectangle.GetRoundnessForRadius(rect, cornerRadius);
        float outlineRoundness = ExtRectangle.GetRoundnessForRadius(outlineRect, cornerRadius - lineThickness);

        Rlgl.PushMatrix();
        Rlgl.Scalef(1f / zoom, 1f / zoom, 1f); // Manually scale since world-space coordinates are funky

        Raylib.DrawRectangleRounded(rect, fillRoundness, 12, new Color(30, 191, 255, 50));
        Raylib.DrawRectangleRoundedLinesEx(outlineRect, outlineRoundness, 12, lineThickness, new Color(30, 191, 255, 255));

        Rlgl.PopMatrix();
    }

    private void UpdateRooms()
    {
        List<Room> rooms;

        if (IsolateSelectedRooms)
            rooms = Rooms.Where(room => ActiveRooms.Contains(room)).ToList();
        else
            rooms = Rooms;

        foreach (Room room in rooms)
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
            // Selected rooms shouldn't be culled imo
            if (!room.Selected && !Raylib.CheckCollisionRecs(room.Bounds, GetVisibleArea()))
                continue;

            if (IsolateSelectedRooms && !ActiveRooms.Contains(room))
            {
                room.DrawSilhouette();
                continue;
            }

            room.Render();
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

    public override void Destroy()
    {
        foreach (Room room in Rooms)
            room.UnloadResources();

        Raylib.UnloadRenderTexture((RenderTexture2D)Surface!);
    }

    public Room? GetRoomUnderMouse()
    {
        Vector2 mouseWorld = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), CameraWrapper.Camera);
        return Rooms.FirstOrDefault(room => Raylib.CheckCollisionPointRec(mouseWorld, room.Bounds));
    }

    public IEnumerable<GetTilesetInfos> GetTilesetInfos(TileGrid.Layer layer)
    {
        if (MapXmls == null)
            return [];

        bool isBackground = layer == TileGrid.Layer.Background;
        TilesetXml xml = isBackground ? MapXmls.BackgroundTiles : MapXmls.ForegroundTiles;

        return xml.GetTilesetInfos(isBackground).OrderBy(info => info.Name, StringComparer.OrdinalIgnoreCase);
    }

    public void SetActiveTool(Tool tool)
    {
        if (ReferenceEquals(ActiveTool, tool))
            return;

        ActiveTool?.OnDeactivated();
        ActiveTool = tool;
        ActiveTool.OnActivated();
        ActiveToolChanged?.Invoke();

        ToolSelector.Refresh();
    }
}
