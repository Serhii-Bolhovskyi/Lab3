namespace Lab_3.Composite;

public abstract class LightNode
{
    public abstract string OuterHTML(int indent = 0);
    
    public virtual IReadOnlyList<LightNode> Children => Array.Empty<LightNode>();
}