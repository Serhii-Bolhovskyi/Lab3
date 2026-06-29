namespace Lab_3.Composite.Command;

public class AddChildCommand : IEditCommand
{
    private readonly LightElementNode _target;
    private readonly LightNode _child;

    public string Description { get; }

    public AddChildCommand(LightElementNode target, LightNode child)
    {
        _target     = target;
        _child      = child;
        Description = $"Add child to <{target.TagName}>";
    }

    public void Execute() => _target.AddChild(_child);

    public void Undo() =>
        _target.RemoveChildAt(_target.ChildCount - 1);
}