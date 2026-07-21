using Lab_3.Composite.Visitor;

namespace Lab_3.Composite;

public class LightTextNode : LightNode
{
    private readonly string _text;
    public LightTextNode(string text) { _text = text; }
    public string Text => _text;


    public override string OuterHTML(int indent = 0) =>
        new string(' ', indent * 2) + _text;
    
    public override void Accept(ILightNodeVisitor visitor) =>
        visitor.VisitText(this);
}