namespace Lab_3.Composite.Command;

public interface IEditCommand
{
    void Execute();
    void Undo();
    string Description { get; }
}