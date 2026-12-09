using Compass.Loading;

namespace Compass.Format.Virtual.XML;

public class MapXmls
{
    public TilesetXml ForegroundTiles = new();
    public TilesetXml BackgroundTiles = new();

    public MapXmls(string celesteRoot)
    {
        // temporary
        // Ideally we should load the path from EverestMeta
        ForegroundTiles.Data = File.ReadAllText(Path.Combine(celesteRoot, AssetLoader.GraphicsPath, "ForegroundTiles.xml"));
        BackgroundTiles.Data = File.ReadAllText(Path.Combine(celesteRoot, AssetLoader.GraphicsPath, "BackgroundTiles.xml"));

        ForegroundTiles.Build();
        BackgroundTiles.Build();
    }
}
