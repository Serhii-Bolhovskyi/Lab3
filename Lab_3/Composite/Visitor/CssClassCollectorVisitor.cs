namespace Lab_3.Composite.Visitor;

public class CssClassCollectorVisitor : ILightNodeVisitor
{
    private readonly HashSet<string> _classes = new();

    public IReadOnlySet<string> Classes => _classes;

    public void VisitElement(LightElementNode node)
    {
        foreach (var cls in node.CssClasses)
            _classes.Add(cls);
    }

    public void VisitText(LightTextNode node) { /* текст класів не має */ }
}