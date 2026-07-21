namespace Lab_3.Composite.Visitor;

public class PrintTreeVisitor : ILightNodeVisitor
{
    private int _depth = 0;

    public void VisitElement(LightElementNode node)
    {
        Console.WriteLine($"{new string(' ', _depth * 2)}<{node.TagName}> " +
                          $"[classes: {string.Join(",", node.CssClasses)}]");
    }

    public void VisitText(LightTextNode node)
    {
        Console.WriteLine($"{new string(' ', _depth * 2)}\"{node.Text}\"");
    }
}