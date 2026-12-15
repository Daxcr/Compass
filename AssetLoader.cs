using Compass.Config;
using Compass.Scripting;
using Compass.UI;
using Raylib_cs;

namespace Compass;

public readonly record struct SpriteRegion(string Page, Rectangle Source, int OffsetX, int OffsetY, int RealWidth, int RealHeight);

public static class AssetLoader
{
    private const string Module = "ASSETS";
    public static readonly string GraphicsPath = Path.Combine("Content", "Graphics");
    public static readonly string AtlasesPath = Path.Combine(GraphicsPath, "Atlases");
    public static readonly string MetaPath = Path.Combine(AtlasesPath, "Gameplay.meta");
    public const string ModPath = "Mods";

    private const int BytesPerPixel = 4;
    private const byte OpaqueAlpha = 255;

    public static Dictionary<string, SpriteRegion> SpriteRegions { get; } = new();

    // Lazy so a page is decoded only once
    private static Dictionary<string, Lazy<Image>> AtlasImages { get; } = new();

    public static async Task LoadEverything()
    {
        LoadVanillaAssets(EditorConfig.Instance!.CelesteRoot!);
        LoadLoennBase();

        await IndexEverything();

        await Task.Delay(2000);
    }

    public static void LoadVanillaAssets(string celesteRoot)
    {
        string metaFile = Path.Combine(celesteRoot, MetaPath);
        string atlasesDirectory = Path.Combine(celesteRoot, AtlasesPath);

        if (!File.Exists(metaFile))
        {
            Logger.Log(Module, Logger.LogType.ERR, $"File {metaFile} doesn't exist");
            Toast.CreateToast(Toast.ToastType.EndOfTheWorld, "Can't find vanilla assets!!!");
            return;
        }

        using BinaryReader reader = new(File.OpenRead(metaFile));

        SkipMetaHeader(reader);

        ushort dataFileCount = reader.ReadUInt16();
        for (int i = 0; i < dataFileCount; i++)
            ReadDataFileEntry(reader, atlasesDirectory);
    }

    public static Texture2D? GetSpriteTexture(string spritePath)
    {
        spritePath = spritePath.Replace("\\", "/");
        if (Cache.TextureCache.TryGetValue(spritePath, out Texture2D cachedTexture))
            return cachedTexture;

        if (!SpriteRegions.TryGetValue(spritePath, out SpriteRegion region))
            return null;

        Image page = AtlasImages[region.Page].Value;

        Image sprite = Raylib.ImageFromImage(page, region.Source);
        Texture2D texture = Raylib.LoadTextureFromImage(sprite);

        // Stops weird anti-aliasing wrapping from occuring
        Raylib.SetTextureFilter(texture, TextureFilter.Point);
        Raylib.SetTextureWrap(texture, TextureWrap.Clamp);

        Raylib.UnloadImage(sprite);

        Cache.TextureCache[spritePath] = texture;
        return texture;
    }

    private static void SkipMetaHeader(BinaryReader reader)
    {
        reader.ReadInt32();
        reader.ReadString();
        reader.ReadInt32();
    }

    private static void ReadDataFileEntry(BinaryReader reader, string atlasesDirectory)
    {
        string dataFileName = reader.ReadString();
        string dataFile = Path.Combine(atlasesDirectory, dataFileName + ".data");
        AtlasImages[dataFileName] = new Lazy<Image>(() => DecodeDataFile(dataFile));

        short spriteCount = reader.ReadInt16();
        for (int i = 0; i < spriteCount; i++)
            ReadSprite(reader, dataFileName);
    }

    private static void ReadSprite(BinaryReader reader, string dataFileName)
    {
        string path = reader.ReadString().Replace('\\', '/');

        short x = reader.ReadInt16();
        short y = reader.ReadInt16();
        short width = reader.ReadInt16();
        short height = reader.ReadInt16();
        short offsetX = reader.ReadInt16();
        short offsetY = reader.ReadInt16();
        short realWidth = reader.ReadInt16();
        short realHeight = reader.ReadInt16();

        SpriteRegions[path] = new SpriteRegion(dataFileName, new Rectangle(x, y, width, height), offsetX, offsetY, realWidth, realHeight);
    }

    private static unsafe Image DecodeDataFile(string dataFile)
    {
        using BinaryReader reader = new(File.OpenRead(dataFile));

        int width = reader.ReadInt32();
        int height = reader.ReadInt32();
        bool alpha = reader.ReadBoolean();

        Image image = Raylib.GenImageColor(width, height, new Color(0, 0, 0, 0));
        int pixelCount = width * height;
        Span<byte> pixels = new(image.Data, pixelCount * BytesPerPixel);

        int pixelIndex = 0;
        while (pixelIndex < pixelCount)
            pixelIndex += WriteRun(reader, alpha, pixels, pixelIndex);

        return image;
    }

    private static int WriteRun(BinaryReader reader, bool hasAlpha, Span<byte> pixels, int startPixel)
    {
        int runLength = reader.ReadByte();
        if (runLength == 0)
            throw new InvalidDataException("Run length can't be 0");

        byte alpha = hasAlpha ? reader.ReadByte() : OpaqueAlpha;
        byte red = 0, green = 0, blue = 0;

        if (alpha > 0)
            (red, green, blue) = ReadColor(reader, alpha);

        int endPixel = System.Math.Min(startPixel + runLength, pixels.Length / BytesPerPixel);
        for (int i = startPixel; i < endPixel; i++)
        {
            int offset = i * BytesPerPixel;
            pixels[offset] = red;
            pixels[offset + 1] = green;
            pixels[offset + 2] = blue;
            pixels[offset + 3] = alpha;
        }

        return runLength;
    }

    private static (byte Red, byte Green, byte Blue) ReadColor(BinaryReader reader, byte alpha)
    {
        // The format stores bytes in B, G, R order for whatever reason
        byte blue = Unpremultiply(reader.ReadByte(), alpha);
        byte green = Unpremultiply(reader.ReadByte(), alpha);
        byte red = Unpremultiply(reader.ReadByte(), alpha);
        return (red, green, blue);
    }

    private static byte Unpremultiply(byte channel, byte alpha) =>
        (byte)System.Math.Min(255, (channel * 255 + alpha / 2) / alpha); // The atlas is stored pre-multiplied

    public static void LoadLoennBase() =>
        LoadLuaFolder(Path.Combine(AppContext.BaseDirectory, "extern", "loenn"));

    public static void LoadLuaFolder(string path)
    {
        Console.WriteLine($"Loading folder: {path}");
        // I doubt anybody would have a big enough folder for an IEnumerable, but who cares :)
        // "future-proofing", they say...
        IEnumerable<string> files = Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories);

        foreach (string file in files)
        {
            if (Path.GetExtension(file) != ".lua")
                continue;

            Console.WriteLine($"Loading: {file}");

            // Gets cached anyways
            new Script(File.ReadAllText(file));
        }
    }

    public static async Task IndexEverything()
    {
        GreeterText.SetText("Indexing...");
        string modPath = Path.Combine(EditorConfig.Instance!.CelesteRoot!, ModPath);

        if (!Path.Exists(modPath))
        {
            Logger.Log(Module, Logger.LogType.WARN, "Nothing to index");
            return;
        }

        IEnumerable<string> packagedMods = Directory.EnumerateFiles(modPath, "*.zip");

        foreach (string mod in packagedMods)
        {

        }
    }
}
