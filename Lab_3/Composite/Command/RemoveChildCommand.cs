namespace Lab_3.Composite.Command;

public class RemoveChildCommand : IEditCommand
{
    private readonly LightElementNode _target;
    private readonly int _index;
    private LightNode? _removedNode; // зберігаємо для Undo

    public string Description { get; }

    public RemoveChildCommand(LightElementNode target, int index)
    {
        _target     = target;
        _index      = index;
        Description = $"Remove child #{index} from <{target.TagName}>";
    }

    public void Execute()
    {
        _removedNode = _target.Children[_index];
        _target.RemoveChildAt(_index);
    }

    public void Undo()
    {
        if (_removedNode != null)
            _target.InsertChildAt(_index, _removedNode);
    }
}