namespace Compass;

public class EditHistory
{
    private readonly Stack<IEditOperation> UndoStack = new();
    private readonly Stack<IEditOperation> RedoStack = new();
    private IEditOperation? SavedOperation;

    public event Action? Changed;

    public bool CanUndo => UndoStack.Count > 0;
    public bool CanRedo => RedoStack.Count > 0;
    public bool IsDirty => !ReferenceEquals(CurrentOperation, SavedOperation);

    private IEditOperation? CurrentOperation =>
        UndoStack.Count > 0 ? UndoStack.Peek() : null;

    public void Push(IEditOperation operation)
    {
        operation.Apply();
        UndoStack.Push(operation);
        RedoStack.Clear();
        Changed?.Invoke();
    }

    public void Undo()
    {
        if (!CanUndo)
            return;

        IEditOperation operation = UndoStack.Pop();
        operation.Undo();
        RedoStack.Push(operation);
        Changed?.Invoke();
    }

    public void Redo()
    {
        if (!CanRedo)
            return;

        IEditOperation operation = RedoStack.Pop();
        operation.Apply();
        UndoStack.Push(operation);
        Changed?.Invoke();
    }

    public void MarkSaved()
    {
        SavedOperation = CurrentOperation;
        Changed?.Invoke();
    }
}
