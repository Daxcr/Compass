using System.Numerics;
using Compass.MapEditor.Operations;
using Raylib_cs;

namespace Compass.MapEditor.Tools;

// better than spamming (int) explicit conversions everywhere
public readonly record struct TilePosition(int X, int Y);

// Other tools like line, rect, ellipse, etc, should inherit from this class
public abstract class ShapeTool : Tool
{
    private List<Room> DragRooms = new();
    private TilePosition DragStart;
    private TilePosition DragEnd;

    protected abstract IEnumerable<TilePosition> GetShapeTiles(TilePosition start, TilePosition end, bool filled);

    public override IEnumerable<OptionGroup> OptionGroups =>
        [Scene.TileSettings.Layer, Scene.TileSettings.Mode, Scene.TileSettings.Material];

    public override void OnDeactivated() =>
        DragRooms = new();

    public override void Update()
    {
        if (DragRooms.Count == 0)
        {
            TryBeginDrag();
            return;
        }

        // Ideally users should be able to press Esc to cancel
        // Not sure how useful this would be, so this feature might be removed
        if (Input.IsKeyPressed(KeyboardKey.Escape))
        {
            DragRooms = new();
            return;
        }

        DragEnd = GetTileUnderMouse();

        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
            CommitDrag();
    }

    private void TryBeginDrag()
    {
        if (!Input.IsMouseButtonPressed(MouseButton.Left))
            return;

        List<Room> targets = GetTargetRooms();
        if (targets.Count == 0)
            return;

        DragRooms = targets;
        DragStart = DragEnd = GetTileUnderMouse();
    }

    private List<Room> GetTargetRooms()
    {
        if (Scene.ActiveRooms.Count > 0)
            return Scene.ActiveRooms.Where(room => !room.Filler).ToList();

        return new();
    }

    private TilePosition GetTileUnderMouse()
    {
        Vector2 mouseWorldPosition = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), Scene.CameraWrapper.Camera);

        return new TilePosition(
            (int)MathF.Floor(mouseWorldPosition.X / TileGrid.TileSize),
            (int)MathF.Floor(mouseWorldPosition.Y / TileGrid.TileSize));
    }

    private void CommitDrag()
    {
        List<Room> rooms = DragRooms;
        DragRooms = new();

        if (Scene.TileSettings.SelectedTile is not char tile)
            return; // Would throwing be better?

        List<TilePosition> worldTiles = GetShapeTiles(DragStart, DragEnd, Scene.TileSettings.IsFilled).ToList();

        List<IEditOperation> operations = rooms
            .Select(room => CreateRoomOperation(room, worldTiles, tile))
            .OfType<IEditOperation>()
            .ToList();

        if (operations.Count > 0)
            Scene.History.Push(new CompoundOperation(operations));

        Scene.IsDirty = true;
    }

    private IEditOperation? CreateRoomOperation(Room room, List<TilePosition> worldTiles, char tile)
    {
        TileGrid? tileset = Scene.TileSettings.GetTileGrid(room);
        if (tileset == null)
            return null;

        List<TilePosition> roomTiles = ClipToRoom(room, worldTiles).ToList();
        return roomTiles.Count > 0 ? new SetTilesOperation(tileset, roomTiles, tile) : null;
    }

    private static IEnumerable<TilePosition> ClipToRoom(Room room, IEnumerable<TilePosition> worldTiles)
    {
        // Floats can be weird, so I'm not going to trust Vector2s
        int originX = (int)(room.Position.X / TileGrid.TileSize);
        int originY = (int)(room.Position.Y / TileGrid.TileSize);
        int widthInTiles = (int)(room.Dimensions.X / TileGrid.TileSize);
        int heightInTiles = (int)(room.Dimensions.Y / TileGrid.TileSize);

        foreach (TilePosition tile in worldTiles)
        {
            int localX = tile.X - originX;
            int localY = tile.Y - originY;

            if (localX >= 0 && localX < widthInTiles && localY >= 0 && localY < heightInTiles)
                yield return new TilePosition(localX, localY);
        }
    }

    public override void RenderPreview()
    {
        if (DragRooms.Count == 0)
            return;

        List<TilePosition> worldTiles = GetShapeTiles(DragStart, DragEnd, Scene.TileSettings.IsFilled).ToList();

        foreach (Room room in DragRooms)
            DrawRoomPreview(room, worldTiles);
    }

    private static void DrawRoomPreview(Room room, List<TilePosition> worldTiles)
    {
        Color previewColour = new(255, 255, 255, 90);

        foreach (TilePosition tile in ClipToRoom(room, worldTiles))
        {
            Vector2 position = room.Position + new Vector2(tile.X, tile.Y) * TileGrid.TileSize;
            Raylib.DrawRectangleV(position, new Vector2(TileGrid.TileSize), previewColour);
        }
    }

    public override List<ToolChoice> GetChoices()
    {
        List<ToolChoice> choices = new();
        choices.Add(new ToolChoice("Air", "0"));

        IEnumerable<GetTilesetInfos> tilesets = Scene.GetTilesetInfos(TileGrid.Layer.Foreground);

        foreach (var tileset in tilesets)
        {
            ToolChoice choice = new() { Name = tileset.Name, ID = tileset.ID.ToString() };
            choices.Add(choice);
        }

        return choices;
    }

    public override void SetChoice(string ID) =>
        Scene.TileSettings.Material.Selected?.Value = ID[0];

    public override bool IsActiveID(string ID) =>
        Scene.TileSettings.SelectedTile == ID[0];
}
