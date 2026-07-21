namespace Lab_3.Composite.Visitor;

public class StatsVisitor : ILightNodeVisitor
{
    public int ElementCount { get; private set; }
    public int TextNodeCount { get; private set; }
    public int CharacterCount { get; private set; }

    public void VisitElement(LightElementNode node) => ElementCount++;

    public void VisitText(LightTextNode node)
    {
        TextNodeCount++;
        CharacterCount += node.Text.Length;
    }

    public void PrintReport()
    {
        Console.WriteLine($"  Елементів       : {ElementCount}");
        Console.WriteLine($"  Текстових вузлів: {TextNodeCount}");
        Console.WriteLine($"  Символів усього : {CharacterCount}");
    }
}