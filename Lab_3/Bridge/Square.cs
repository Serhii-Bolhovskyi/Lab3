namespace Lab_3.Bridge;

public class Square : Shape
{
    private readonly double _side;

    public Square(IRenderer renderer, double side) : base(renderer)
    {
        _side = side;
    }

    public override void Draw() => Renderer.RenderSquare(_side);

    public override double Area() => _side * _side;
}