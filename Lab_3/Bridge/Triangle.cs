namespace Lab_3.Bridge;

public class Triangle : Shape
{
    private readonly double _base;
    private readonly double _height;

    public Triangle(IRenderer renderer, double baseLength, double height)
        : base(renderer)
    {
        _base   = baseLength;
        _height = height;
    }

    public override void Draw() => Renderer.RenderTriangle(_base, _height);

    public override double Area() => 0.5 * _base * _height;
}