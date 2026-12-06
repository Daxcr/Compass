using System.Numerics;
using Compass.Math;
using Raylib_cs;

namespace Compass.Format.Virtual;

public class Room
{
    public required Element Self;
    public required bool Filler;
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

    public void Update(Scene parent)
    {
        CalculateSelection(parent);

        if (ForegroundTiles == null && !Filler)
        {
            ForegroundTiles = new()
            {
                Parent = this,
                _Layer = Tileset.Layer.Foreground
            };

            ForegroundTiles.Tiles = Tileset.ParseTiles(ForegroundTiles.GetRawTileData());
        }

        if (BackgroundTiles == null && !Filler)
        {
            BackgroundTiles = new()
            {
                Parent = this,
                _Layer = Tileset.Layer.Background
            };

            BackgroundTiles.Tiles = Tileset.ParseTiles(BackgroundTiles.GetRawTileData());
        }
    }

    private void CalculateSelection(Scene parent)
    {
        Vector2 mouseWorldPosition = Raylib.GetScreenToWorld2D(
            Raylib.GetMousePosition(),
            parent.CameraWrapper.Camera
        );

        if (!Raylib.IsMouseButtonPressed(MouseButton.Left) ||
            !Raylib.CheckCollisionPointRec(mouseWorldPosition, Bounds))
            return;

        if (!Raylib.IsKeyDown(KeyboardKey.LeftShift))
        {
            foreach (Room room in parent.ActiveRooms)
                room.Selected = false;

            parent.ActiveRooms.Clear();
        }
        if (!parent.ActiveRooms.Contains(this))
            parent.ActiveRooms.Add(this);

        Selected = true;
    }

    public void Render(Scene parent)
    {
        Raylib.DrawRectangleRec(Bounds, GetBaseColour());

        BackgroundTiles?.Render();
        ForegroundTiles?.Render();

        if (Selected)
            DrawHandles(parent);

        if (Filler)
            return;

        Raylib.DrawRectangleLinesEx(Bounds, 1f / parent.CameraWrapper.Camera.Zoom, GetOutlineColour());

        Vector2 namePosition = Position + new Vector2(2f / parent.CameraWrapper.Camera.Zoom);

        Raylib.DrawTextEx(
            Scene.Font,
            Name,
            namePosition,
            Scene.FontSize / parent.CameraWrapper.Camera.Zoom,
            1f / parent.CameraWrapper.Camera.Zoom,
            GetOutlineColour()
        );
    }

    private const float HandleThickness = 5f;
    private const float HandleLength = 40f;
    private const float HandleGap = 7f;
    private const float HandleRoundness = 1f;
    private const int HandleSegments = 6;

    private readonly Dictionary<Rectangle, Vector2> HandleRectangles = [];
    private float CachedZoom = float.NaN;
    private Vector2 CachedDimensions;

    private void DrawHandles(Scene parent)
    {
        float zoom = parent.CameraWrapper.Camera.Zoom;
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
        Color colour;
        if (Selected)
            colour = new Color(255, 255, 255, 50);
        else
            colour = new Color(255, 255, 255, 20);

        if (Filler)
            colour.A = (byte)(colour.A / 2.6667f);

        return colour;
    }

    private Color GetOutlineColour()
    {
        Color baseColour = GetBaseColour();
        baseColour.A *= 4;
        return baseColour;
    }
}
