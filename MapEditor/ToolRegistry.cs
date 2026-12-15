using Compass.MapEditor;
using Compass.MapEditor.Tools;

namespace Compass.MapEditor;

public static class ToolRegistry
{
    private static readonly List<Func<MapScene, Tool>> Factories = new()
    {
        scene => new RectangleTool { Scene = scene },
        scene => new PlacementTool { Scene = scene },
        scene => new SelectTool { Scene = scene },
        scene => new RoomTool { Scene = scene },
    };

    public static void Register(Func<MapScene, Tool> factory) =>
        Factories.Add(factory);

    public static List<Tool> CreateTools(MapScene scene) =>
        Factories.Select(factory => factory(scene)).ToList();
}
