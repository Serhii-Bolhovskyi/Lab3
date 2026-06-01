namespace Lab_3.Bridge;

public class RasterRenderer : IRenderer
{
    public void RenderCircle(double radius) =>
        Console.WriteLine($"Drawing Circle as pixels (radius={radius})");

    public void RenderSquare(double side) =>
        Console.WriteLine($"Drawing Square as pixels (side={side})");

    public void RenderTriangle(double baseLength, double height) =>
        Console.WriteLine($"Drawing Triangle as pixels (base={baseLength}, height={height})");
}