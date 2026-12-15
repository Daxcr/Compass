namespace Compass.MapEditor;

public record GetTilesetInfos(char ID, string Name);

public class TileSettings
{
    public OptionGroup Layer { get; }
    public OptionGroup Mode { get; }
    public OptionGroup Material { get; }

    private readonly Func<TileGrid.Layer, IEnumerable<GetTilesetInfos>> GetMaterials;

    public TileSettings(Func<TileGrid.Layer, IEnumerable<GetTilesetInfos>> getMaterials)
    {
        GetMaterials = getMaterials;

        Layer = new OptionGroup
        {
            ID = "layer",
            Options =
            [
                new Option { Label = "Foreground Tiles", Value = TileGrid.Layer.Foreground, HasVisibilityToggle = true },
                new Option { Label = "Background Tiles", Value = TileGrid.Layer.Background, HasVisibilityToggle = true }
            ]
        };

        Mode = new OptionGroup
        {
            ID = "mode",
            Options =
            [
                new Option { Label = "Fill", Value = true },
                new Option { Label = "Line", Value = false }
            ]
        };

        Material = new OptionGroup { ID = "material", Searchable = true };

        Layer.SelectionChanged += _ => RefreshMaterials();
        RefreshMaterials();
    }

    public TileGrid.Layer ActiveLayer =>
        Layer.Selected?.Value is TileGrid.Layer layer ? layer : TileGrid.Layer.Foreground;

    public bool IsFilled =>
        Mode.Selected?.Value is true;

    public char? SelectedTile =>
        Material.Selected?.Value as char?;

    public TileGrid? GetTileGrid(Room room) =>
        ActiveLayer == TileGrid.Layer.Foreground ? room.ForegroundTiles : room.BackgroundTiles;

    public void RefreshMaterials()
    {
        char? previousTile = SelectedTile;

        List<Option> options = new()
        {
            new Option { Label = "Air", Value = '0' }
        };

        options.AddRange(GetMaterials(ActiveLayer).Select(info => new Option { Label = info.Name, Value = info.ID }));

        int restoredIndex = options.FindIndex(option => option.Value is char id && id == previousTile);
        Material.SetOptions(options, restoredIndex >= 0 ? restoredIndex : 0);

        foreach (var option in options)
            Console.WriteLine(option.Label);
    }
}
