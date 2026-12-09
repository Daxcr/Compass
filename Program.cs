using Compass;
using Compass.Config;
using Compass.Loading;
using Compass.UI;
using Raylib_cs;

string data = File.ReadAllText(".config.jsonc");
EditorConfig.Reload(data);

const int ScreenWidth = 1280;
const int ScreenHeight = 720;

Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.Msaa4xHint);
Raylib.InitWindow(ScreenWidth, ScreenHeight, "Compass Editor");
Raylib.SetTargetFPS(-1);
Raylib.SetExitKey(KeyboardKey.Null);
Raylib.SetTraceLogLevel(TraceLogLevel.Warning);

AssetLoader.LoadVanillaAssets(EditorConfig.Instance!.CelesteRoot!);

Scene scene = new();

Interactive essentials = UIBuild.BuildEssentials();

while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    scene.Tick();
    Raylib.DrawFPS(12, 12);
    Raylib.EndDrawing();
}
