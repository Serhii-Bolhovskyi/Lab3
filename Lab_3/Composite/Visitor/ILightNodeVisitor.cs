namespace Lab_3.Composite.Visitor;

public interface ILightNodeVisitor
{
    void VisitElement(LightElementNode node);
    void VisitText(LightTextNode node);
}