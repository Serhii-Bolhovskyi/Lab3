namespace Lab_3.Composite;

public class LightElementNode : LightNode
{
    public string TagName { get; }
    public DisplayType Display  { get; }
    public ClosingType Closing  { get; }
    
    public IReadOnlyList<string> CssClasses => _cssClasses;
    public IReadOnlyList<LightNode> Children => _children;
    public int ChildCount => _children.Count;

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

        if (cssClasses != null)
            _cssClasses.AddRange(cssClasses);
    }
    
    public LightElementNode Add(LightNode child)
    {
        if (Closing == ClosingType.Single)
            throw new InvalidOperationException(
                $"Single tag <{TagName}/> cannot have children.");
        _children.Add(child);
        return this;
    }

    // Базові операції, якими керують Команди
    public void AddChild(LightNode child) => _children.Add(child);

    public void RemoveChildAt(int index) => _children.RemoveAt(index);

    public void InsertChildAt(int index, LightNode child) =>
        _children.Insert(index, child);

    public void AddClass(string cssClass) => _cssClasses.Add(cssClass);

    public void RemoveClass(string cssClass) => _cssClasses.Remove(cssClass);
    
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