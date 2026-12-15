namespace Compass;

public interface IEditOperation
{
    void Apply();
    void Undo();
}
