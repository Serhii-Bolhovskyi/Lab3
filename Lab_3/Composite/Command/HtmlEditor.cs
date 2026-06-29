namespace Lab_3.Composite.Command;

public class HtmlEditor
{
    private readonly Stack<IEditCommand> _undoStack = new();
    private readonly Stack<IEditCommand> _redoStack = new();

    public void Execute(IEditCommand command)
    {
        command.Execute();
        _undoStack.Push(command);
        _redoStack.Clear();

        Console.WriteLine($"[Execute] {command.Description}");
    }

    public void Undo()
    {
        if (_undoStack.Count == 0)
        {
            Console.WriteLine("[Undo] Історія порожня.");
            return;
        }

        var command = _undoStack.Pop();
        command.Undo();
        _redoStack.Push(command);

        Console.WriteLine($"[Undo] Скасовано: {command.Description}");
    }
    public void Redo()
    {
        if (_redoStack.Count == 0)
        {
            Console.WriteLine("[Redo] Немає скасованих дій.");
            return;
        }

        var command = _redoStack.Pop();
        command.Execute();
        _undoStack.Push(command);

        Console.WriteLine($"[Redo] Повторено: {command.Description}");
    }

    public void PrintHistory()
    {
        Console.WriteLine($"Undo stack: {_undoStack.Count} | Redo stack: {_redoStack.Count}");
    }
}