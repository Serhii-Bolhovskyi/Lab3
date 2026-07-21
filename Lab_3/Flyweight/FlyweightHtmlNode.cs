using Lab_3.Composite;
using Lab_3.Composite.Visitor;

namespace Lab_3.Flyweight;

public sealed class FlyweightHtmlNode : LightNode
{
    private readonly ElementTypeFlyweight _fw;   // спільний стан
    private readonly string              _text;  // зовнішній стан

    public FlyweightHtmlNode(ElementTypeFlyweight fw, string text)
    {
        _fw   = fw;
        _text = text;
    }

    public override string OuterHTML(int indent = 0)
    {
        string pad = new string(' ', indent * 2);
        return $"{pad}<{_fw.TagName}>{_text}</{_fw.TagName}>";
    }

    public override void Accept(ILightNodeVisitor visitor)
    {
        throw new NotImplementedException();
    }
}