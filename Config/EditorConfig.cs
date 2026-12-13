using System.Text.Json;
using Compass.UI;

namespace Compass.Config;

public class EditorConfig
{
    public static EditorConfig? Instance;
    public string? CelesteRoot { get; set; } = null;

    public EditorConfig() =>
        Instance = this;

    public static void Reload(string data) =>
        JsonSerializer.Deserialize<EditorConfig>(data);

    public void Write()
    {
        string data = JsonSerializer.Serialize(this);
        string path = Path.Combine(AppContext.BaseDirectory, ".config.jsonc");

        if (!Path.Exists(AppContext.BaseDirectory))
        {
            Toast.CreateToast(Toast.ToastType.VeryBad, "Failed to save config");
            return;
        }

        File.WriteAllText(path, data);
        Toast.CreateToast(Toast.ToastType.Normal, "Saved config");
    }
}
