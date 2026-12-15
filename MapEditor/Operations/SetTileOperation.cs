using Compass.MapEditor.Tools;

namespace Compass.MapEditor.Operations;

public class SetTilesOperation : IEditOperation
{
    private readonly TileGrid TileGrid;
    private readonly List<TilePosition> Positions;
    private readonly char[] PreviousTiles;
    private readonly char NewTile;

    public SetTilesOperation(TileGrid tileset, List<TilePosition> positions, char newTile)
    {
        TileGrid = tileset;
        Positions = positions;
        NewTile = newTile;
        PreviousTiles = positions.Select(position => tileset.GetTile(position.X, position.Y)).ToArray();
    }

    public void Apply()
    {
        foreach (TilePosition position in Positions)
            TileGrid.SetTile(position.X, position.Y, NewTile);

        TileGrid.EnsureSurface();
    }

    public void Undo()
    {
        for (int i = 0; i < Positions.Count; i++)
            TileGrid.SetTile(Positions[i].X, Positions[i].Y, PreviousTiles[i]);

        TileGrid.EnsureSurface();
    }
}
