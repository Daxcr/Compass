using Compass.Loading;
using Raylib_cs;

namespace Compass.Format.Virtual;

public class Tileset : Object
{
    public char[,]? Tiles;
    public RenderTexture2D? Surface = null;
    public Texture2D? Texture = null;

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

    public override void Create() { }
    public override void Update() =>
        EnsureSurface();

    public override void Render()
    {
        // Surface could still be null because of an early return in GenerateSurface()
        if (Surface == null)
            return;

        Rectangle source = new(0, 0, Surface.Value.Texture.Width, -Surface.Value.Texture.Height);
        Raylib.DrawTextureRec(Surface.Value.Texture, source, Parent.Position, Color.White);
    }

    public void EnsureSurface()
    {
        if (Surface == null)
            GenerateSurface();
    }

    public void UnloadSurface()
    {
        if (Surface == null)
            return;

        Raylib.UnloadRenderTexture(Surface.Value);
        Surface = null;
    }

    private void GenerateSurface()
    {
        if (Tiles is null)
            return;

        int width = Tiles.GetLength(0);
        int height = Tiles.GetLength(1);

        if (width == 0 || height == 0)
            return;

        Surface = Raylib.LoadRenderTexture(width * TileSize, height * TileSize);

        Raylib.BeginTextureMode((RenderTexture2D)Surface);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char tile = Tiles[x, y];
                if (tile == '0')
                    continue;

                Raylib.DrawRectangle(x * TileSize, y * TileSize, TileSize, TileSize, GetTilesetColour(tile));
            }
        }

        Raylib.EndTextureMode();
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

        Color colour = Raylib.ColorFromHSV(hue, 0.8f, 0.9f);
        if (_Layer == Layer.Background)
            colour.A /= 2;
        return colour;
    }
}
