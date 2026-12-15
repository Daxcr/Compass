using System.Numerics;
using System.Text;
using Raylib_cs;

namespace Compass.MapEditor;

public class TileGrid : Object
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

    public Dictionary<char, Color> MissingTileGridColours = new();

    public string? GetRawTileData()
    {
        Element? layerElement = Parent.Self?.__children.FirstOrDefault(child => child.__name == GetLayerName(_Layer));
        Self = layerElement;

        return layerElement?.Attributes.GetValueOrDefault("innerText") as string;
    }

    public static char[,] ParseTiles(string? rawTileData, int widthInTiles, int heightInTiles)
    {
        // The base size should be set immediately, so the tilegrid can fit a whole room even if it is optimised
        char[,] tiles = new char[widthInTiles, heightInTiles];
        string[] rows = (rawTileData ?? "").ReplaceLineEndings("\n").Split('\n');

        for (int y = 0; y < heightInTiles; y++)
        {
            string row = y < rows.Length ? rows[y] : "";
            for (int x = 0; x < widthInTiles; x++)
                tiles[x, y] = x < row.Length ? row[x] : '0';
        }

        return tiles;
    }

    public const int TileSize = 8;

    public override void Create() =>
        Texture = AssetLoader.GetSpriteTexture("tilesets/template");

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

        Surface = RenderTextureFactory.LoadColourOnly(width * TileSize, height * TileSize);

        Raylib.SetTextureFilter(Surface.Value.Texture, TextureFilter.Point);
        Raylib.SetTextureWrap(Surface.Value.Texture, TextureWrap.Clamp);

        Raylib.BeginTextureMode((RenderTexture2D)Surface);
        Raylib.ClearBackground(Color.Blank); // My laptop would display old GPU memory as an image??? lmfaooo

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                PlaceTile(x, y);
            }
        }

        Raylib.EndTextureMode();
    }

    private Dictionary<Vector2, TileGridSlice?> Cache = new();
    private void PlaceTile(int x, int y)
    {
        char tile = Tiles![x, y];
        if (tile == '0')
            return;

        TilesetXml xml = _Layer == Layer.Foreground ?
            Parent.Parent.MapXmls!.ForegroundTiles :
            Parent.Parent.MapXmls!.BackgroundTiles;

        Vector2 position = new(x, y);
        if (!Cache.TryGetValue(position, out TileGridSlice? s))
        {
            s = xml.GetTileData(tile, BuildNeighbours(x, y, tile, xml), position);
            Cache.Add(position, s);
        }

        if (s is not TileGridSlice slice)
        {
            Raylib.DrawRectangle(x * TileSize, y * TileSize, TileSize, TileSize, GetTileGridColour(tile));
            return;
        }

        DrawTile(x, y, slice.Column, slice.Row, (Texture2D)AssetLoader.GetSpriteTexture("tilesets/" + slice.TileGridSprite)!);
    }

    private string BuildNeighbours(int x, int y, char tile, TilesetXml xml)
    {
        StringBuilder builder = new(11);

        for (int offsetY = -1; offsetY <= 1; offsetY++)
        {
            if (offsetY != -1)
                builder.Append('-');

            for (int offsetX = -1; offsetX <= 1; offsetX++)
                builder.Append(IsSolid(x + offsetX, y + offsetY, tile, xml) ? '1' : '0');
        }

        string neighbours = builder.ToString();

        if (neighbours != "111-111-111")
            return neighbours;

        return IsPadding(x, y, tile, xml) ? "padding" : "center";
    }

    private bool IsPadding(int x, int y, char tile, TilesetXml xml) =>
        !IsSolid(x - 2, y, tile, xml) || !IsSolid(x + 2, y, tile, xml) ||
        !IsSolid(x, y - 2, tile, xml) || !IsSolid(x, y + 2, tile, xml);

    private bool IsSolid(int x, int y, char tile, TilesetXml xml)
    {
        if (x < 0 || y < 0 || x >= Tiles!.GetLength(0) || y >= Tiles.GetLength(1))
            return true;

        char otherTile = Tiles[x, y];
        return otherTile != '0' && (otherTile == tile || !xml.Ignores(tile, otherTile));
    }

    private static void DrawTile(int x, int y, int row, int column, Texture2D texture)
    {
        Rectangle sourceArea = new(
            row * TileSize,
            column * TileSize,
            TileSize,
            TileSize
        );

        Raylib.DrawTextureRec(texture, sourceArea, new Vector2(x * TileSize, y * TileSize), Color.White);
    }

    private Color GetTileGridColour(char tileID)
    {
        if (MissingTileGridColours.TryGetValue(tileID, out Color colour))
            return colour;

        Color randomColour = RandomColourFromCharacter(tileID);
        MissingTileGridColours.Add(tileID, randomColour);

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

    public void SetTile(int x, int y, char tile)
    {
        if (Tiles is null || x < 0 || y < 0 || x >= Tiles.GetLength(0) || y >= Tiles.GetLength(1))
            return;

        if (Tiles[x, y] == tile)
            return;

        Tiles[x, y] = tile;
        InvalidateCacheAround(x, y);
        UnloadSurface();
    }

    private void InvalidateCacheAround(int x, int y)
    {
        // IsPadding() looks two tiles out
        for (int offsetY = -2; offsetY <= 2; offsetY++)
        {
            for (int offsetX = -2; offsetX <= 2; offsetX++)
                Cache.Remove(new Vector2(x + offsetX, y + offsetY));
        }
    }

    public char GetTile(int x, int y)
    {
        if (Tiles is null || x < 0 || y < 0 || x >= Tiles.GetLength(0) || y >= Tiles.GetLength(1))
            return '0';

        return Tiles[x, y];
    }
}
