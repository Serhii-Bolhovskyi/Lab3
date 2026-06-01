namespace Lab_3.Bridge;

public interface IRenderer
{
    void RenderCircle(double radius);
    void RenderSquare(double side);
    void RenderTriangle(double baseLength, double height);
}