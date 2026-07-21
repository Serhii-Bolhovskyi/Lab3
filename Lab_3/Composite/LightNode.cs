using Lab_3.Composite.Visitor;

namespace Lab_3.Composite;

public abstract class LightNode
{
    public abstract string OuterHTML(int indent = 0);
    
    public abstract void Accept(ILightNodeVisitor visitor);
}