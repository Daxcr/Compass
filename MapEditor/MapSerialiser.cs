using System.Text;
using Compass.UI;

namespace Compass.MapEditor;

public static class MapSerialiser
{
    public enum SerialiserOutput
    {
        OK,
        NOT_A_MAP,
        MALFORMED
    }
    private const string Module = "SERIALISER";
    private const string Header = "CELESTE MAP";
    private const string TileDataAttributeName = "innerText";

    private enum AttributeType : byte
    {
        Bool = 0,
        Byte = 1,
        Short = 2,
        Int = 3,
        Float = 4,
        LookupString = 5,
        RawString = 6,
        RunLengthString = 7
    }

    public static Root DeserialiseFile(string path, out SerialiserOutput output)
    {
        try
        {
            Logger.Log(Module, Logger.LogType.INFO, $"Loading map: {path}");
            using FileStream stream = File.OpenRead(path);

            Root root = Deserialise(stream, out SerialiserOutput _output);
            output = _output;
            root.Path = path;

            return root;
        }
        catch (Exception ex)
        {
            output = SerialiserOutput.MALFORMED;
            Logger.Log(Module, Logger.LogType.ERR, $"Tried to load a malformed map.\n{ex}");
            return new();
        }
    }

    public static void SerialiseFile(Root map, string path)
    {
        using FileStream stream = File.Create(path);
        Serialise(map, stream);
    }

    public static Root Deserialise(Stream stream, out SerialiserOutput output)
    {
        using BinaryReader reader = new(stream, Encoding.UTF8, leaveOpen: true);

        if (reader.ReadString() != Header)
        {
            Logger.Log(Module, Logger.LogType.ERR, $"Missing header. This likely isn't a Celeste map.");
            output = SerialiserOutput.NOT_A_MAP;
            return new();
        }

        string package = reader.ReadString();
        string[] lookup = ReadLookup(reader);

        Root map = new() { package = package };
        ReadElement(reader, lookup, map);

        output = SerialiserOutput.OK;
        return map;
    }

    public static void Serialise(Root map, Stream stream)
    {
        string? package = map.package;

        if (package is null)
        {
            string fallback = "unknown";
            Logger.Log(Module, Logger.LogType.WARN, $"Root needs a package. Defaulting to \"{fallback}\" as a fallback name.");
            package = fallback;
        }

        LookupTable lookup = new();
        CollectStrings(map, lookup);

        using BinaryWriter writer = new(stream, Encoding.UTF8, leaveOpen: true);
        writer.Write(Header);
        writer.Write(package);
        writer.Write(checked((ushort)lookup.Strings.Count));
        foreach (string text in lookup.Strings)
            writer.Write(text);

        WriteElement(writer, lookup, map);
    }

    private static string[] ReadLookup(BinaryReader reader)
    {
        string[] lookup = new string[reader.ReadUInt16()];
        for (int i = 0; i < lookup.Length; i++)
            lookup[i] = reader.ReadString();

        return lookup;
    }

    private static void ReadElement(BinaryReader reader, string[] lookup, Element element)
    {
        element.__name = lookup[reader.ReadUInt16()];

        byte attributeCount = reader.ReadByte();
        for (int i = 0; i < attributeCount; i++)
        {
            string attributeName = lookup[reader.ReadUInt16()];
            element.Attributes[attributeName] = ReadValue(reader, lookup);
        }

        ushort childCount = reader.ReadUInt16();
        for (int i = 0; i < childCount; i++)
        {
            Element child = new();
            ReadElement(reader, lookup, child);
            element.__children.Add(child);
        }
    }

    private static object ReadValue(BinaryReader reader, string[] lookup)
    {
        AttributeType type = (AttributeType)reader.ReadByte();

        return type switch
        {
            AttributeType.Bool => reader.ReadBoolean(),
            AttributeType.Byte => reader.ReadByte(),
            AttributeType.Short => reader.ReadInt16(),
            AttributeType.Int => reader.ReadInt32(),
            AttributeType.Float => reader.ReadSingle(),
            AttributeType.LookupString => lookup[reader.ReadUInt16()],
            AttributeType.RawString => reader.ReadString(),
            AttributeType.RunLengthString => ReadRunLengthString(reader),
            _ => throw new InvalidDataException($"Unknown attribute type {(byte)type}.")
        };
    }

    private static string ReadRunLengthString(BinaryReader reader)
    {
        ushort byteCount = reader.ReadUInt16();
        StringBuilder builder = new();

        for (int i = 0; i < byteCount; i += 2)
        {
            byte repeatCount = reader.ReadByte();
            char character = (char)reader.ReadByte();
            builder.Append(character, repeatCount);
        }

        return builder.ToString();
    }

    private static string NameOf(Element element) =>
        element.__name ?? throw new InvalidDataException("Element is missing a name.");

    private static void CollectStrings(Element element, LookupTable lookup)
    {
        lookup.Add(NameOf(element));

        foreach ((string attributeName, object attributeValue) in element.Attributes)
        {
            lookup.Add(attributeName);

            if (attributeValue is string text && attributeName != TileDataAttributeName)
                lookup.Add(text);
        }

        foreach (Element child in element.__children)
            CollectStrings(child, lookup);
    }

    private static void WriteElement(BinaryWriter writer, LookupTable lookup, Element element)
    {
        writer.Write(lookup.IndexOf(NameOf(element)));
        writer.Write(checked((byte)element.Attributes.Count));

        foreach ((string attributeName, object attributeValue) in element.Attributes)
        {
            writer.Write(lookup.IndexOf(attributeName));
            WriteValue(writer, lookup, attributeValue);
        }

        writer.Write(checked((ushort)element.__children.Count));
        foreach (Element child in element.__children)
            WriteElement(writer, lookup, child);
    }

    private static void WriteValue(BinaryWriter writer, LookupTable lookup, object value)
    {
        switch (value)
        {
            case bool boolValue:
                writer.Write((byte)AttributeType.Bool);
                writer.Write(boolValue);
                break;
            case byte byteValue:
                writer.Write((byte)AttributeType.Byte);
                writer.Write(byteValue);
                break;
            case short shortValue:
                writer.Write((byte)AttributeType.Short);
                writer.Write(shortValue);
                break;
            case int intValue:
                writer.Write((byte)AttributeType.Int);
                writer.Write(intValue);
                break;
            case float floatValue:
                writer.Write((byte)AttributeType.Float);
                writer.Write(floatValue);
                break;
            case string text:
                WriteString(writer, lookup, text);
                break;
            default:
                // Should it throw? It probable wasn't a good idea adding this
                // Yell at me to fix this later
                throw new InvalidDataException($"Unsupported attribute type {value.GetType().Name}.");
        }
    }

    private static void WriteString(BinaryWriter writer, LookupTable lookup, string text)
    {
        if (lookup.TryGetIndex(text, out ushort index))
        {
            writer.Write((byte)AttributeType.LookupString);
            writer.Write(index);
            return;
        }

        byte[]? runLengthBytes = EncodeRunLength(text);
        bool runLengthIsSmaller = runLengthBytes is not null && runLengthBytes.Length < text.Length && runLengthBytes.Length <= ushort.MaxValue;

        if (runLengthIsSmaller)
        {
            writer.Write((byte)AttributeType.RunLengthString);
            writer.Write((ushort)runLengthBytes!.Length);
            writer.Write(runLengthBytes);
            return;
        }

        writer.Write((byte)AttributeType.RawString);
        writer.Write(text);
    }

    private static byte[]? EncodeRunLength(string text)
    {
        if (text.Any(character => character > 0x7F))
            return null;

        List<byte> encoded = [];
        int position = 0;

        while (position < text.Length)
        {
            int runLength = CountRun(text, position);
            encoded.Add((byte)runLength);
            encoded.Add((byte)text[position]);
            position += runLength;
        }

        return encoded.ToArray();
    }

    private static int CountRun(string text, int startPosition)
    {
        int runLength = 1;
        while (startPosition + runLength < text.Length && text[startPosition + runLength] == text[startPosition] && runLength < byte.MaxValue)
            runLength++;
        return runLength;
    }

    private sealed class LookupTable
    {
        private readonly Dictionary<string, ushort> Indexes = [];
        public List<string> Strings { get; } = [];

        public void Add(string text)
        {
            if (Indexes.ContainsKey(text))
                return;

            Indexes[text] = checked((ushort)Strings.Count);
            Strings.Add(text);
        }

        public ushort IndexOf(string text) =>
            Indexes[text];
        public bool TryGetIndex(string text, out ushort index) =>
            Indexes.TryGetValue(text, out index);
    }
}
