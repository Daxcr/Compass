using System.Numerics;
using Compass.Loading;
using Raylib_cs;

namespace Compass.Format.Virtual;

public class Decal : Object
{
    public static readonly Color DefaultColour = new(200, 200, 40, 120);
    public Texture2D? Texture = null;
    public SpriteRegion? Region = null;

    private float ScaleX = 1;
    private float ScaleY = 1;
    private float RotationDegrees = 0;

    public override void Render()
    {
        float x = Position.X + Parent.Position.X;
        float y = Position.Y + Parent.Position.Y;

        if (Texture is null || Region is null)
        {
            Raylib.DrawRectangleRec(new Rectangle(x - 2, y - 2, 4, 4), DefaultColour);
            return;
        }

        DrawSprite(Texture.Value, Region.Value, x, y);
    }

    private void DrawSprite(Texture2D texture, SpriteRegion region, float x, float y)
    {
        float absoluteScaleX = MathF.Abs(ScaleX);
        float absoluteScaleY = MathF.Abs(ScaleY);

        Vector2 origin;
        origin.X = region.RealWidth * 0.5f + region.OffsetX;
        origin.Y = region.RealHeight * 0.5f + region.OffsetY;

        Vector2 pivot;
        pivot.X = (ScaleX < 0 ? region.Source.Width - origin.X : origin.X) * absoluteScaleX;
        pivot.Y = (ScaleY < 0 ? region.Source.Height - origin.Y : origin.Y) * absoluteScaleY;

        Rectangle source = new(0, 0, ScaleX < 0 ? -texture.Width : texture.Width, ScaleY < 0 ? -texture.Height : texture.Height);
        Rectangle destination = new(x, y, texture.Width * absoluteScaleX, texture.Height * absoluteScaleY);

        Raylib.DrawTexturePro(texture, source, destination, new Vector2(pivot.X, pivot.Y), RotationDegrees, Color.White);
    }

    public override void Create()
    {
        ScaleX = ReadNumber("scaleX", 1);
        ScaleY = ReadNumber("scaleY", 1);
        RotationDegrees = ReadNumber("rotation", 0);

        if (!Self!.TryGetAttribute("texture", out string textureName))
            return;

        string spritePath = Path.ChangeExtension("decals/" + textureName.Replace("\\", "/"), null);
        if (!AssetLoader.SpriteRegions.TryGetValue(spritePath, out SpriteRegion region))
            return;

        Region = region;
        Texture = AssetLoader.GetSpriteTexture(spritePath);
    }

    // Maybe I'll make this public and put it in a central class idk
    private float ReadNumber(string attributeName, float fallback) =>
        Self!.Attributes.TryGetValue(attributeName, out object? value) ? Convert.ToSingle(value) : fallback;

    public override void Update() { }
}
