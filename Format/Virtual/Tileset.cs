using Raylib_cs;

namespace Compass.Format.Virtual;

public class Tileset
{
    public Element? Self;
    public char[,]? Tiles;
    public required Room Parent;

    public enum Layer { Background, Foreground }
    public required Layer _Layer;
    private static readonly Dictionary<Layer, string> LayerNames = new()
    {
        { Layer.Background, "bg" },
        { Layer.Foreground, "solids" },
    };
    public static string GetLayerName(Layer layer) =>
        LayerNames[layer];

    public Dictionary<char, Color> MissingTilesetColours = new();

    public string? GetRawTileData()
    {
        Element? layerElement = Parent.Self?.__children.FirstOrDefault(child => child.__name == GetLayerName(_Layer));
        Self = layerElement;

        return layerElement?.Attributes.GetValueOrDefault("innerText") as string;
    }

    public static char[,] ParseTiles(string? rawTileData)
    {
        if (string.IsNullOrEmpty(rawTileData))
            return new char[0, 0];

        string[] rows = rawTileData.ReplaceLineEndings("\n").Split('\n');
        int columnCount = rows.Max(row => row.Length);
        char[,] tiles = new char[columnCount, rows.Length];

        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < columnCount; x++)
                tiles[x, y] = x < rows[y].Length ? rows[y][x] : '0';
        }

        return tiles;
    }

    public const int TileSize = 8;

    public void Render()
    {
        if (Tiles is null)
            return;

        int width = Tiles.GetLength(0);
        int height = Tiles.GetLength(1);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char tile = Tiles[x, y];
                if (tile == '0')
                    continue;

                Raylib.DrawRectangle((int)Parent.Position.X + (x * TileSize), (int)Parent.Position.Y + (y * TileSize), TileSize, TileSize, GetTilesetColour(tile));
            }
        }
    }

    private Color GetTilesetColour(char tileID)
    {
        if (MissingTilesetColours.TryGetValue(tileID, out Color colour))
            return colour;

        Color randomColour = RandomColourFromCharacter(tileID);
        MissingTilesetColours.Add(tileID, randomColour);

        return randomColour;
    }

    private Color RandomColourFromCharacter(char seed)
    {
        Random random = new(seed);
        byte hue = (byte)random.Next(256);

        Color colour = Raylib.ColorFromHSV(hue, 0.75f, 0.9f);
        if (_Layer == Layer.Background)
            colour.A /= 2;
        return colour;
    }
}
