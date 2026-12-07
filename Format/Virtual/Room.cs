using System.Numerics;
using Compass.Math;
using Raylib_cs;

namespace Compass.Format.Virtual;

public class Room
{
    public required Element Self;
    public required bool Filler;
    public required Scene Parent;
    public Vector2 Position { get; set
        {
            field = value;
            Bounds = new Rectangle()
            {
                X = Position.X,
                Y = Position.Y,
                Width = Dimensions.X,
                Height = Dimensions.Y
            };
        }
    }
    public Vector2 Dimensions { get; set
        {
            field = value;
            Bounds = new Rectangle()
            {
                X = Position.X,
                Y = Position.Y,
                Width = Dimensions.X,
                Height = Dimensions.Y
            };
        }
    }
    public required string Name { get; set
        {
            field = value;
            if (!Filler)
                Self.Attributes["name"] = field;
        }
    }
    public bool Selected = false;
    public Rectangle Bounds;
    public Tileset? ForegroundTiles;
    public Tileset? BackgroundTiles;
    public List<Object> Objects = new();

    public const float SwitchToLODZoom = 0.25f;
    public const float DisableRenderingZoom = 0.025f;
    public const float DisableLabelRenderingZoom = 0.05f;
    public const int LODSize = 8; // 1 tile per pixel
    public RenderTexture2D? LOD;

    public static readonly Dictionary<byte, Color> RoomTints = new()
    {
        { 0, new(255, 255, 255) },
        { 1, new(255, 230, 10) },
        { 2, new(20, 200, 20) },
        { 3, new(60, 240, 255) },
        { 4, new(20, 50, 255) },
        { 5, new(255, 80, 255) },
        { 6, new(255, 30, 30) },
    };

    private Color Tint;

    public void GenerateTint()
    {
        if (!Self.Attributes.TryGetValue("c", out object? c))
        {
            Tint = RoomTints[0];
            return;
        }

        if (RoomTints.TryGetValue((byte)c, out Color colour))
            Tint = colour;
        else
            Tint = RoomTints[0];
    }

    public void Create()
    {
        GenerateTint();

        BackgroundTiles = new()
        {
            Parent = this,
            _Layer = Tileset.Layer.Background
        };
        ForegroundTiles = new()
        {
            Parent = this,
            _Layer = Tileset.Layer.Foreground
        };

        BackgroundTiles.Tiles = Tileset.ParseTiles(BackgroundTiles.GetRawTileData());
        ForegroundTiles.Tiles = Tileset.ParseTiles(ForegroundTiles.GetRawTileData());

        Objects.Add(BackgroundTiles);

        Element? bgdecalElement = Self.__children.FirstOrDefault(child => child.__name == "bgdecals");

        foreach (Element child in bgdecalElement?.__children ?? [])
        {
            Decal bgdecal = new()
            {
                Position = new Vector2(Convert.ToSingle(child.Attributes["x"]), Convert.ToSingle(child.Attributes["y"])),
                Parent = this,
                Self = child
            };

            Objects.Add(bgdecal);
        }

        Objects.Add(ForegroundTiles);

        Element? triggersElement = Self.__children.FirstOrDefault(child => child.__name == "triggers");

        foreach (Element child in triggersElement?.__children ?? [])
        {
            Trigger trigger = new()
            {
                Position = new Vector2(Convert.ToSingle(child.Attributes["x"]), Convert.ToSingle(child.Attributes["y"])),
                Dimensions = new Vector2(Convert.ToSingle(child.Attributes["width"]), Convert.ToSingle(child.Attributes["height"])),
                Parent = this,
                Self = child
            };

            Objects.Add(trigger);
        }

        Element? entitiesElement = Self.__children.FirstOrDefault(child => child.__name == "entities");

        foreach (Element child in entitiesElement?.__children ?? [])
        {
            Entity entity = new()
            {
                Position = new Vector2(Convert.ToSingle(child.Attributes["x"]), Convert.ToSingle(child.Attributes["y"])),
                Parent = this,
                Self = child
            };

            Objects.Add(entity);
        }

        Element? fgdecalElement = Self.__children.FirstOrDefault(child => child.__name == "fgdecals");

        foreach (Element child in fgdecalElement?.__children ?? [])
        {
            Decal fgdecal = new()
            {
                Position = new Vector2(Convert.ToSingle(child.Attributes["x"]), Convert.ToSingle(child.Attributes["y"])),
                Parent = this,
                Self = child
            };

            Objects.Add(fgdecal);
        }

        foreach (Object obj in Objects)
            obj.Create();
    }
    public void Update()
    {
        CalculateSelection();

        if (!Selected && !Raylib.CheckCollisionRecs(Bounds, Parent.GetVisibleArea()))
        {
            UnloadResources();
            return;
        }

        float zoom = Parent.CameraWrapper.Camera.Zoom;
        if (zoom < SwitchToLODZoom && zoom > DisableRenderingZoom && LOD == null)
            GenerateLOD();

        foreach (Object obj in Objects)
            obj.Update();
    }

    private void UnloadResources()
    {
        UnloadLOD();
        BackgroundTiles?.UnloadSurface();
        ForegroundTiles?.UnloadSurface();
    }

    public void UnloadLOD()
    {
        if (LOD == null)
            return;

        Raylib.UnloadRenderTexture((RenderTexture2D)LOD);
        LOD = null;
    }

    private void GenerateLOD()
    {
        int lodWidth = System.Math.Max(1, (int)Dimensions.X / LODSize);
        int lodHeight = System.Math.Max(1, (int)Dimensions.Y / LODSize);

        // Surfaces must exist first because generating one ends the active texture mode
        BackgroundTiles?.EnsureSurface();
        ForegroundTiles?.EnsureSurface();

        LOD = Raylib.LoadRenderTexture(lodWidth, lodHeight);

        Camera2D lodCamera = new()
        {
            Target = Position,
            Offset = Vector2.Zero,
            Rotation = 0f,
            Zoom = 1f / LODSize
        };

        Raylib.BeginTextureMode((RenderTexture2D)LOD);
        Raylib.ClearBackground(Color.Blank);
        Raylib.BeginMode2D(lodCamera);

        foreach (Object obj in Objects)
            obj.Render();

        Raylib.EndMode2D();
        Raylib.EndTextureMode();
    }

    private void CalculateSelection()
    {
        Vector2 mouseWorldPosition = Raylib.GetScreenToWorld2D(
            Raylib.GetMousePosition(),
            Parent.CameraWrapper.Camera
        );

        if (!Raylib.IsMouseButtonPressed(MouseButton.Left) ||
            !Raylib.CheckCollisionPointRec(mouseWorldPosition, Bounds))
            return;

        if (!Raylib.IsKeyDown(KeyboardKey.LeftShift))
        {
            foreach (Room room in Parent.ActiveRooms)
                room.Selected = false;

            Parent.ActiveRooms.Clear();
        }
        if (!Parent.ActiveRooms.Contains(this))
            Parent.ActiveRooms.Add(this);

        Selected = true;
    }

    public void Render()
    {
        Raylib.DrawRectangleRec(Bounds, GetBaseColour());

        float zoom = Parent.CameraWrapper.Camera.Zoom;
        if (zoom > DisableRenderingZoom || Selected)
            RenderObjects();

        Vector2 namePosition = Position + new Vector2(2f / Parent.CameraWrapper.Camera.Zoom);

        if (zoom > DisableLabelRenderingZoom)
            Raylib.DrawTextEx(
                Scene.Font,
                Name,
                namePosition,
                Scene.FontSize / Parent.CameraWrapper.Camera.Zoom,
                1f / Parent.CameraWrapper.Camera.Zoom,
                GetOutlineColour()
            );

        if (Filler)
            return;

        Raylib.DrawRectangleLinesEx(Bounds, 1f / Parent.CameraWrapper.Camera.Zoom, GetOutlineColour());
    }

    private void RenderObjects()
    {
        if (UseLOD() && LOD != null)
        {
            Rectangle source = new(0, 0, LOD.Value.Texture.Width, -LOD.Value.Texture.Height);
            Raylib.DrawTexturePro(LOD.Value.Texture, source, Bounds, Vector2.Zero, 0f, Color.White);
        }
        else
        {
            foreach (Object obj in Objects)
                obj.Render();
        }
    }

    public bool UseLOD() =>
        Parent.CameraWrapper.Camera.Zoom < SwitchToLODZoom && !Selected;

    private const float HandleThickness = 3f;
    private const float HandleLength = 40f;
    private const float HandleGap = 7f;
    private const float HandleRoundness = 1f;
    private const int HandleSegments = 6;

    private readonly Dictionary<Rectangle, Vector2> HandleRectangles = [];
    private float CachedZoom = float.NaN;
    private Vector2 CachedDimensions;

    public void DrawHandles()
    {
        float zoom = Parent.CameraWrapper.Camera.Zoom;
        if (zoom != CachedZoom || Dimensions != CachedDimensions)
            RefreshHandles(zoom);

        foreach (Rectangle handleRect in HandleRectangles.Keys)
            DrawHandle(handleRect);
    }

    public void RefreshHandles(float zoom)
    {
        HandleRectangles.Clear();
        CachedZoom = zoom;
        CachedDimensions = Dimensions;

        float thickness = HandleThickness / zoom;
        float length = HandleLength / zoom;

        length = System.Math.Clamp(length, 0, System.Math.Min(Dimensions.X, Dimensions.Y) / 6);
        if (length < thickness * 2)
            length = thickness * 2;

        float gap = HandleGap / zoom;
        float centeredX = (Dimensions.X - length) / 2;
        float centeredY = (Dimensions.Y - length) / 2;

        Rectangle rect = new()
        {
            X = -(gap + thickness),
            Y = centeredY,
            Width = thickness,
            Height = length
        };
        HandleRectangles[rect] = new Vector2(-1, 0);

        rect.X = Dimensions.X + gap;
        HandleRectangles[rect] = new Vector2(1, 0);

        rect = new()
        {
            X = centeredX,
            Y = -(gap + thickness),
            Width = length,
            Height = thickness
        };
        HandleRectangles[rect] = new Vector2(0, -1);

        rect.Y = Dimensions.Y + gap;
        HandleRectangles[rect] = new Vector2(0, 1);

        float cornerArmLength = length * 0.667f;
        AddCornerHandle(new Vector2(0, 0), new Vector2(-1, -1), thickness, cornerArmLength, gap);
        AddCornerHandle(new Vector2(Dimensions.X, 0), new Vector2(1, -1), thickness, cornerArmLength, gap);
        AddCornerHandle(new Vector2(0, Dimensions.Y), new Vector2(-1, 1), thickness, cornerArmLength, gap);
        AddCornerHandle(new Vector2(Dimensions.X, Dimensions.Y), new Vector2(1, 1), thickness, cornerArmLength, gap);
    }

    private void AddCornerHandle(Vector2 corner, Vector2 outward, float thickness, float armLength, float gap)
    {
        float outerX = corner.X + (outward.X * (gap + thickness));
        float outerY = corner.Y + (outward.Y * (gap + thickness));
        float innerX = corner.X + (outward.X * gap);
        float innerY = corner.Y + (outward.Y * gap);
        float armEndX = outerX - (outward.X * armLength);
        float armEndY = outerY - (outward.Y * armLength);

        HandleRectangles[CreateRectangle(outerX, outerY, innerX, armEndY)] = outward;
        HandleRectangles[CreateRectangle(outerX, outerY, armEndX, innerY)] = outward;
    }

    private static Rectangle CreateRectangle(float firstX, float firstY, float secondX, float secondY)
    {
        return new Rectangle
        {
            X = System.Math.Min(firstX, secondX),
            Y = System.Math.Min(firstY, secondY),
            Width = System.Math.Abs(firstX - secondX),
            Height = System.Math.Abs(firstY - secondY)
        };
    }

    private void DrawHandle(Rectangle handleRect)
    {
        Rectangle worldRect = ExtRectangle.AddPositions(handleRect, Bounds);
        Raylib.DrawRectangleRounded(worldRect, HandleRoundness, HandleSegments, Color.White);
    }

    private Color GetBaseColour()
    {
        Color colour = Tint;
        if (Selected)
            colour.A = 35;
        else
            colour.A = 16;

        if (Filler)
            colour.A = (byte)(colour.A / 1.2f);

        return colour;
    }

    private Color GetOutlineColour()
    {
        Color baseColour = GetBaseColour();
        baseColour.A *= 6;

        baseColour.R *= 2;
        baseColour.G *= 2;
        baseColour.B *= 2;

        return baseColour;
    }
}
