using System.Collections.Concurrent;
using Raylib_cs;

namespace Compass;

public static class Cache
{
    // Ideally compass can load images later when they're needed
    public static ConcurrentDictionary<string, string> LocationCache = new();
    public static Dictionary<string, Texture2D> TextureCache = new();
}
