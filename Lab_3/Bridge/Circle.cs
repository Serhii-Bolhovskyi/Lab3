namespace Lab_3.Bridge;

public class Circle : Shape
{
    private readonly double _radius;

    public Circle(IRenderer renderer, double radius) : base(renderer)
    {
        _radius = radius;
    }

    public override void Draw() => Renderer.RenderCircle(_radius);

    public override double Area() => Math.PI * _radius * _radius;
}