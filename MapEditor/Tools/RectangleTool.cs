namespace Compass.MapEditor.Tools;

public class RectangleTool : ShapeTool
{
    public override string Name => "Rectangle";

    protected override IEnumerable<TilePosition> GetShapeTiles(TilePosition start, TilePosition end, bool filled)
    {
        int left = System.Math.Min(start.X, end.X);
        int right = System.Math.Max(start.X, end.X);
        int top = System.Math.Min(start.Y, end.Y);
        int bottom = System.Math.Max(start.Y, end.Y);
        int width = right - left + 1;
        int height = bottom - top + 1;

        for (int i = 0; i < width * height; i++)
        {
            int x = left + i % width;
            int y = top + i / width;
            bool onEdge = x == left || x == right || y == top || y == bottom;

            if (filled || onEdge)
                yield return new TilePosition(x, y);
        }
    }
}
