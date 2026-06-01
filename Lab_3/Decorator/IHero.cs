namespace Lab_3.Decorator;

public interface IHero
{
    string Name { get; }
    int Attack { get; }
    int Defense { get; }
    string GetDescription();
}