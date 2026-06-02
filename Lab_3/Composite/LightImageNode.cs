using Lab_3.Composite.Strategy;

namespace Lab_3.Composite;

public class LightImageNode : LightNode
{
    public string Href { get; }
    public string Alt  { get; }

    private readonly IImageLoadStrategy _strategy;
    private byte[]? _cachedData;

    public LightImageNode(string href, string alt = "")
    {
        Href      = href;
        Alt       = alt;
    
        _strategy = ImageStrategyResolver.Resolve(href);
    }
    
    public LightImageNode(string href, string alt, IImageLoadStrategy strategy)
    {
        Href      = href;
        Alt       = alt;
        _strategy = strategy;
    }
    
    public byte[] LoadImage()
    {
        if (_cachedData != null)
        {
            Console.WriteLine($" [Image] Повертаємо кешовані дані для '{Href}'");
            return _cachedData;
        }

        _cachedData = _strategy.Load(Href);
        return _cachedData;
    }

    public override string OuterHTML(int indent = 0)
    {
        string pad = new string(' ', indent * 2);
        return $"{pad}<img src=\"{Href}\" alt=\"{Alt}\"/>";
    }
}