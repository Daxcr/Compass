using System.Collections.Concurrent;
using Raylib_cs;

namespace Compass.Format;

public static class Cache
{
    public static ConcurrentDictionary<string, string> LocationCache = new();
    public static Dictionary<string, Texture2D> TextureCache = new();
}
