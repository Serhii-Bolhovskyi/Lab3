using Lab_3.Composite;

namespace Lab_3.Flyweight;

public sealed class ElementTypeFlyweight
{
    public string      TagName { get; }
    public DisplayType Display { get; }
    public ClosingType Closing { get; }

    public ElementTypeFlyweight(string tag, DisplayType d, ClosingType c)
    {
        TagName = tag;
        Display = d;
        Closing = c;
    }
}