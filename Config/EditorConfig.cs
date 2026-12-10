using System.Text.Json;

namespace Compass.Config;

public class EditorConfig
{
    public static EditorConfig? Instance;
    public string? CelesteRoot { get; set; }

    public EditorConfig() =>
        Instance = this;

    public static void Reload(string data) =>
        JsonSerializer.Deserialize<EditorConfig>(data);

    public static void CreateFresh() =>
        new EditorConfig();
}
