namespace Lab_3.Composite.Strategy;

public interface IImageLoadStrategy
{
    byte[] Load(string href);
}