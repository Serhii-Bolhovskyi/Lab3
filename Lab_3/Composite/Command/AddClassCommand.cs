namespace Lab_3.Composite.Command;

public class AddClassCommand : IEditCommand
{
    private readonly LightElementNode _target;
    private readonly string _cssClass;

    public string Description { get; }

    public AddClassCommand(LightElementNode target, string cssClass)
    {
        _target     = target;
        _cssClass   = cssClass;
        Description = $"Add class '{cssClass}' to <{target.TagName}>";
    }

    public void Execute() => _target.AddClass(_cssClass);
    public void Undo()    => _target.RemoveClass(_cssClass);
}