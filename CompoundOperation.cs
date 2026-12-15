namespace Compass;

public class CompoundOperation : IEditOperation
{
    private readonly List<IEditOperation> Operations;

    public CompoundOperation(List<IEditOperation> operations)
    {
        Operations = operations;
    }

    public void Apply()
    {
        foreach (IEditOperation operation in Operations)
            operation.Apply();
    }

    public void Undo()
    {
        for (int i = Operations.Count - 1; i >= 0; i--)
            Operations[i].Undo();
    }
}
