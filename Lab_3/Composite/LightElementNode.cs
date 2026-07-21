using Lab_3.Composite.State;
using Lab_3.Composite;

public class LightElementNode : LightNode
{
    public string TagName { get; }
    public DisplayType Display  { get; }
    public ClosingType Closing  { get; }
    
    public IReadOnlyList<string> CssClasses => _cssClasses;
    public int ChildCount => _children.Count;
    
    public IDomState State { get; private set; }

    private readonly List<string>    _cssClasses = new();
    private readonly List<LightNode> _children   = new();
    
    public LightElementNode(
        string tagName,
        DisplayType display = DisplayType.Block,
        ClosingType closing = ClosingType.WithClosingTag,
        IEnumerable<string>? cssClasses = null)
    {
        TagName = tagName;
        Display = display;
        Closing = closing;
        State = new CreatedState();

        if (cssClasses != null)
            _cssClasses.AddRange(cssClasses);
    }
    
    internal void SetState(IDomState newState)
    {
        Console.WriteLine($"  [Transition] <{TagName}>: {State.Name} → {newState.Name}");
        State = newState;
    }
    
    internal void AddClassInternal(string cssClass) => _cssClasses.Add(cssClass);
    
    public void Insert() => State.Insert(this);
    public void Remove() => State.Remove(this);
    public void ApplyClass(string newClass) => State.Update(this, newClass);
    
    public LightElementNode Add(LightNode child)
    {
        if (Closing == ClosingType.Single)
            throw new InvalidOperationException(
                $"Single tag <{TagName}/> cannot have children.");
        _children.Add(child);
        return this;
    }

    public LightElementNode AddClass(string cssClass)
    {
        _cssClasses.Add(cssClass);
        return this;
    }
    
    private string BuildOpenTag()
    {
        string classes = _cssClasses.Count > 0
            ? $" class=\"{string.Join(" ", _cssClasses)}\""
            : "";

        return Closing == ClosingType.Single
            ? $"<{TagName}{classes}/>"
            : $"<{TagName}{classes}>";
    }
    
    public string InnerHTML(int indent = 0)
    {
        if (_children.Count == 0) return "";

        var sb = new System.Text.StringBuilder();
        foreach (var child in _children)
            sb.AppendLine(child.OuterHTML(indent));
        
        return sb.ToString().TrimEnd('\r', '\n');
    }
    
    public override string OuterHTML(int indent = 0)
    {
        string pad = new string(' ', indent * 2);

        if (Closing == ClosingType.Single)
            return pad + BuildOpenTag();

        if (_children.Count == 0)
            return $"{pad}{BuildOpenTag()}</{TagName}>";
        
        if (Display == DisplayType.Block)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine(pad + BuildOpenTag());
            foreach (var child in _children)
                sb.AppendLine(child.OuterHTML(indent + 1));
            sb.Append(pad + $"</{TagName}>");
            return sb.ToString();
        }
        else
        {
            string inner = string.Concat(_children.Select(c => c.OuterHTML()));
            return $"{pad}{BuildOpenTag()}{inner}</{TagName}>";
        }
    }

    public override string ToString() => OuterHTML();
}