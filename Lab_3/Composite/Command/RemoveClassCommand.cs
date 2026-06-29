namespace Lab_3.Composite.Command;

public class RemoveClassCommand : IEditCommand
{
    private readonly LightElementNode _target;
    private readonly string _cssClass;

    public string Description { get; }

    public RemoveClassCommand(LightElementNode target, string cssClass)
    {
        _target     = target;
        _cssClass   = cssClass;
        Description = $"Remove class '{cssClass}' from <{target.TagName}>";
    }

    public void Execute() => _target.RemoveClass(_cssClass);
    public void Undo()    => _target.AddClass(_cssClass);
}