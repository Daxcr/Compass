using System.Numerics;
using Raylib_cs;

namespace Compass.Format.Virtual;

public class CompassMetadata
{
    public required Scene Parent;
    public required Element Self;
    public Element? Comments;
    public void Create()
    {
        Comments = Self.GetOrCreateChild("Comments");
    }

    public void DrawComments()
    {
        foreach (Element child in Comments!.__children)
        {
            Rectangle rect = new()
            {
                X = Convert.ToSingle(child.Attributes["x"]),
                Y = Convert.ToSingle(child.Attributes["y"]),
                Width = 56,
                Height = 6
            };
            Raylib.DrawRectangleRec(rect, new Color(60, 60, 68, 200));
            Raylib.DrawRectangleLinesEx(rect, 0.2f, new Color(150, 150, 170, 255));

            Vector2 offsetTextPosition = new(rect.X + 1, rect.Y + 1.4f);
            Vector2 textPosition = new(rect.X + 1, rect.Y + 1);
            Raylib.DrawTextEx(Bootstrap.LargeFont, "Hello, World!", offsetTextPosition, 4, 0.2f, new Color(0, 0, 20, 100));
            Raylib.DrawTextEx(Bootstrap.LargeFont, "Hello, World!", textPosition, 4, 0.2f, Color.White);
        }
    }

    public Element CreateComment(Vector2 position, string commentMessage)
    {
        Element comment = Comments!.CreateChild(Guid.NewGuid().ToString());
        comment.Attributes["message"] = commentMessage;
        comment.Attributes["x"] = position.X;
        comment.Attributes["y"] = position.Y;
        return comment;
    }
}
