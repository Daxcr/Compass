using Compass.UI;

namespace Compass.MapEditor;

public class MapXmls
{
    public TilesetXml ForegroundTiles = new();
    public TilesetXml BackgroundTiles = new();

    public MapXmls(string celesteRoot)
    {
        // temporary
        // Ideally we should load the path from EverestMeta

        string fgTilePath = Path.Combine(celesteRoot, AssetLoader.GraphicsPath, "ForegroundTiles.xml");
        string bgTilePath = Path.Combine(celesteRoot, AssetLoader.GraphicsPath, "BackgroundTiles.xml");

        if (Path.Exists(fgTilePath))
        {
            ForegroundTiles.Data = File.ReadAllText(fgTilePath);
        }
        else
        {
            Logger.Log("XMLs", Logger.LogType.WARN, $"Cannot find FGTiles XML: {fgTilePath}");
            Toast.CreateToast(Toast.ToastType.Bad, $"Cannot find FGTiles XML: {fgTilePath}");
        }

        if (Path.Exists(bgTilePath))
        {
            BackgroundTiles.Data = File.ReadAllText(bgTilePath);
        }
        else
        {
            Logger.Log("XMLs", Logger.LogType.WARN, $"Cannot find BGTiles XML: {bgTilePath}");
            Toast.CreateToast(Toast.ToastType.Bad, $"Cannot find BGTiles XML: {bgTilePath}");
        }

        ForegroundTiles.Build();
        BackgroundTiles.Build();
    }
}
