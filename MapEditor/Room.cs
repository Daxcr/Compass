using System.Numerics;
using Raylib_cs;

namespace Compass.MapEditor;

public class Room
{
    public required Element Self;
    public required bool Filler;
    public required MapScene Parent;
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
    public TileGrid? ForegroundTiles;
    public TileGrid? BackgroundTiles;
    public char SelectedTileID = '1';
    public List<Object> Objects = new();

    public const float SwitchToLODZoom = 0.25f;
    public const float DisableRenderingZoom = 0.025f;
    public const float DisableLabelRenderingZoom = 0.05f;
    public const int LODSize = 8; // 1 tile per pixel
    public RenderTexture2D? LOD;

    public int WidthInTiles => ((int)Dimensions.X + TileGrid.TileSize - 1) / TileGrid.TileSize;
    public int HeightInTiles => ((int)Dimensions.Y + TileGrid.TileSize - 1) / TileGrid.TileSize;

    public static readonly Dictionary<byte, Color> RoomTints = new()
    {
        { 0, new(255, 255, 255) },
        { 1, new(255, 233, 39) },
        { 2, new(48, 207, 48) },
        { 3, new(83, 242, 255) },
        { 4, new(48, 75, 255) },
        { 5, new(255, 101, 255) },
        { 6, new(255, 57, 57) },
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
            _Layer = TileGrid.Layer.Background
        };
        ForegroundTiles = new()
        {
            Parent = this,
            _Layer = TileGrid.Layer.Foreground
        };

        BackgroundTiles.Tiles = TileGrid.ParseTiles(BackgroundTiles.GetRawTileData(), WidthInTiles, HeightInTiles);
        ForegroundTiles.Tiles = TileGrid.ParseTiles(ForegroundTiles.GetRawTileData(), WidthInTiles, HeightInTiles);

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
    private const double ResourceUnloadDelay = 60.0;
    private double LastVisibleTime = Raylib.GetTime();
    private bool ResourcesUnloaded;

    public void Update()
    {
        if (!Parent.IsolateSelectedRooms)
            CalculateRoomSelection();

        if (!Selected && !Raylib.CheckCollisionRecs(Bounds, Parent.GetVisibleArea()))
        {
            UnloadLOD();
            UnloadIfOffscreenTooLong();
            return;
        }

        LastVisibleTime = Raylib.GetTime();
        ResourcesUnloaded = false;

        float zoom = Parent.CameraWrapper.Camera.Zoom;
        if (zoom < SwitchToLODZoom && zoom > DisableRenderingZoom && LOD == null)
            GenerateLOD();

        foreach (Object obj in Objects)
            obj.Update();
    }

    private void UnloadIfOffscreenTooLong()
    {
        if (ResourcesUnloaded || Raylib.GetTime() - LastVisibleTime < ResourceUnloadDelay)
            return;

        UnloadResources();

        // Without this, every off-screen frame after the first minute would unload again
        ResourcesUnloaded = true;
    }

    public void UnloadResources()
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

        LOD = RenderTextureFactory.LoadColourOnly(lodWidth, lodHeight);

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

    private void CalculateRoomSelection()
    {
        Vector2 mouseWorldPosition = Raylib.GetScreenToWorld2D(
            Raylib.GetMousePosition(),
            Parent.CameraWrapper.Camera
        );

        if (!Input.IsMouseButtonPressed(MouseButton.Left) ||
            !Input.IsHovering(Bounds, mouseWorldPosition) ||
            Input.IsMouseButtonDown(MouseButton.Right) ||
            Selected)
            return;

        if (!Input.IsKeyDown(KeyboardKey.LeftShift))
        {
            foreach (Room room in Parent.ActiveRooms)
                room.Selected = false;

            Parent.ActiveRooms.Clear();
        }
        if (!Parent.ActiveRooms.Contains(this))
            Parent.ActiveRooms.Add(this);

        Input.ConsumeMouseButton(MouseButton.Left);

        Selected = true;
    }

    public void Render()
    {
        Raylib.DrawRectangleRec(Bounds, Scene.Background);
        Raylib.DrawRectangleRec(Bounds, GetBaseColour());

        float zoom = Parent.CameraWrapper.Camera.Zoom;
        if (zoom > DisableRenderingZoom || Selected)
            RenderObjects();

        Vector2 nameShadowPosition = Position + (new Vector2(6f, 7f) / Parent.CameraWrapper.Camera.Zoom);
        Vector2 namePosition = Position + new Vector2(6f / Parent.CameraWrapper.Camera.Zoom);

        if (zoom > DisableLabelRenderingZoom)
        {
            Raylib.DrawTextEx(
                Program.Font,
                Name,
                nameShadowPosition,
                Program.FontSize / Parent.CameraWrapper.Camera.Zoom,
                Program.FontSpacing / Parent.CameraWrapper.Camera.Zoom,
                new Color(0, 0, 0, 150)
            );

            Raylib.DrawTextEx(
                Program.Font,
                Name,
                namePosition,
                Program.FontSize / Parent.CameraWrapper.Camera.Zoom,
                Program.FontSpacing / Parent.CameraWrapper.Camera.Zoom,
                GetTextColour()
            );
        }

        float outlineThickness = Selected && !Parent.IsolateSelectedRooms ? 3.5f : 1f;
        float blackOutlineThickness = Selected && !Parent.IsolateSelectedRooms ? 1f : 0f;
        Raylib.DrawRectangleLinesEx(Bounds, outlineThickness / Parent.CameraWrapper.Camera.Zoom, GetOutlineColour());
        Raylib.DrawRectangleLinesEx(Bounds, blackOutlineThickness / Parent.CameraWrapper.Camera.Zoom, Color.Black);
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

    public void DrawSilhouette()
    {
        if (Filler)
            Raylib.DrawRectangleRec(Bounds, GetSilhouetteColour());
        else
            Raylib.DrawRectangleLinesEx(Bounds, 1 / Parent.CameraWrapper.Camera.Zoom, GetSilhouetteColour());
    }

    private Color GetBaseColour()
    {
        Color colour = Tint;

        // I believe it looks better when a room has its background at a higher
        // opacity, regardless if it is isolated or not
        colour.A = Selected ? (byte)40 : (byte)16;

        if (Filler)
            colour.A = (byte)(colour.A / 1.5f);

        return colour;
    }

    private Color GetOutlineColour()
    {
        Camera2D camera = Parent.CameraWrapper.Camera;
        Vector2 screenPosition = Raylib.GetWorldToScreen2D(Position, camera);

        Rectangle rect = new()
        {
            X = screenPosition.X,
            Y = screenPosition.Y,
            Width = Dimensions.X * camera.Zoom,
            Height = Dimensions.Y * camera.Zoom,
        };

        bool hovering = Input.IsHovering(rect);
        if (Selected && (!Parent.IsolateSelectedRooms || hovering))
            return Filler ? Color.Yellow : Color.White;

        if (Filler)
            return Color.Blank;

        Color baseColour = GetBaseColour();
        baseColour.A *= 10;

        baseColour.R *= 2;
        baseColour.G *= 2;
        baseColour.B *= 2;

        return baseColour;
    }

    private Color GetTextColour()
    {
        Color baseColour = GetBaseColour();
        baseColour.A = Filler ? (byte)100 : (byte)255;

        baseColour.R *= 2;
        baseColour.G *= 2;
        baseColour.B *= 2;

        return baseColour;
    }

    private Color GetSilhouetteColour()
    {
        Color colour = GetBaseColour();
        colour.A = Filler ? (byte)9 : (byte)80;

        return colour;
    }
}
