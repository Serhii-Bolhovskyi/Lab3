namespace Lab_3.Composite.Visitor;

public class ValidationVisitor : ILightNodeVisitor
{
    public List<string> Issues { get; } = new();

    private static readonly HashSet<string> VoidTags = new() { "img", "br", "hr", "input" };

    public void VisitElement(LightElementNode node)
    {
        if (node.Closing == ClosingType.Single && node.ChildCount > 0)
            Issues.Add($"<{node.TagName}/> позначений як Single, але має дочірні вузли.");
        
        if (node.TagName == "img" && node.CssClasses.Count == 0)
            Issues.Add($"<img> без жодного CSS-класу.");

        if (VoidTags.Contains(node.TagName) && node.Closing != ClosingType.Single)
            Issues.Add($"<{node.TagName}> має бути ClosingType.Single.");
    }

    public void VisitText(LightTextNode node)
    {
        if (string.IsNullOrWhiteSpace(node.Text))
            Issues.Add("Знайдено порожній текстовий вузол.");
    }
}