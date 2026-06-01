namespace Lab_3.Bridge;

public class VectorRenderer : IRenderer
{
    public void RenderCircle(double radius) =>
        Console.WriteLine($"Drawing Circle as vectors (radius={radius})");

    public void RenderSquare(double side) =>
        Console.WriteLine($"Drawing Square as vectors (side={side})");

    public void RenderTriangle(double baseLength, double height) =>
        Console.WriteLine($"Drawing Triangle as vectors (base={baseLength}, height={height})");
}