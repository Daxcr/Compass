using System.Numerics;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Compass.MapEditor;

// bro I'm sorry this is the worst code I've ever written
// RIP to whoever has to maintain this pile of steaming shit

public class TilesetXml : Xml
{
    Dictionary<char, XElement> Tilesets = new();

    public void Build()
    {
        Tilesets.Clear();

        var tilesets = XElement?.Elements("Tileset");

        if (XElement is null || tilesets is null)
            return;

        foreach (XElement tileset in tilesets)
        {
            string? tilesetId = (string?)tileset.Attribute("id");

            if (string.IsNullOrEmpty(tilesetId))
                continue;

            // Using add rather than the indexer so a duplicate id makes compass kill itself (sorry, I'll actually implement something good later lmao)
            Tilesets.Add(tilesetId[0], tileset);
        }
    }
    public TileGridSlice? GetTileData(char tilesetID, string neighbours, Vector2 position)
    {
        if (!Tilesets.TryGetValue(tilesetID, out XElement? data))
            return null;

        string[]? tileOptions = ((string?)FindMatchingSet(data, neighbours)?.Attribute("tiles"))?.Split(';');

        // there's no valid option in the xml (perhaps I could fallback instead?)
        if (tileOptions is not { Length: > 0 })
            return null;

        string[] coordinates = tileOptions[PickVariantIndex(position, tileOptions.Length)].Split(',');
        return new TileGridSlice((string?)data.Attribute("path") ?? "", int.Parse(coordinates[0]), int.Parse(coordinates[1]));
    }

    private XElement? FindMatchingSet(XElement tileset, string neighbours)
    {
        XElement? ownMatch = tileset.Elements("set").FirstOrDefault(set => MaskMatches((string?)set.Attribute("mask"), neighbours));
        string? copyId = (string?)tileset.Attribute("copy");

        if (ownMatch != null || string.IsNullOrEmpty(copyId) || !Tilesets.TryGetValue(copyId[0], out XElement? template))
            return ownMatch;

        return FindMatchingSet(template, neighbours);
    }

    private static bool MaskMatches(string? mask, string neighbours) =>
        mask?.Length == neighbours.Length && mask.Zip(neighbours).All(pair => pair.First == 'x' || pair.First == pair.Second);

    // I was using new Random() before... don't do that. Twas not a fast editor
    private static int PickVariantIndex(Vector2 position, int variantCount) =>
        (int)((uint)unchecked((int)position.X * 73856093 ^ (int)position.Y * 19349663) % (uint)variantCount);

    public bool Ignores(char tilesetID, char otherTile) =>
        Tilesets.TryGetValue(tilesetID, out XElement? data) &&
        (string?)data.Attribute("ignores") is { } ignores &&
        (ignores == "*" || ignores.Split(',').Contains(otherTile.ToString()));

    public IEnumerable<GetTilesetInfos> GetTilesetInfos(bool isBackground) =>
        Tilesets.Select(pair => new GetTilesetInfos(pair.Key, GetDisplayName(pair.Value, isBackground)));

    private static string GetDisplayName(XElement tileset, bool isBackground)
    {
        string? displayName = (string?)tileset.Attribute("displayName");
        if (!string.IsNullOrEmpty(displayName))
            return displayName;

        string path = (string?)tileset.Attribute("path") ?? "";
        string fileName = path.Replace('\\', '/').Split('/')[^1];

        if (isBackground && fileName.Length > 2 && fileName.StartsWith("bg", StringComparison.Ordinal))
            fileName = fileName[2..];

        return Humanise(fileName);
    }

    private static string Humanise(string name)
    {
        string spaced = name.Replace('_', ' ').Replace('/', ' ');
        spaced = Regex.Replace(spaced, "(?<=[a-z])(?=[A-Z])", " ");

        IEnumerable<string> words = spaced
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..]);

        return string.Join(' ', words);
    }
}

public record struct TileGridSlice(string TileGridSprite, int Column, int Row);
