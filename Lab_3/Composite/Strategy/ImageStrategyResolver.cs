namespace Lab_3.Composite.Strategy;

public static class ImageStrategyResolver
{
    public static IImageLoadStrategy Resolve(string href)
    {
        // http:// або https:// - мережева стратегія
        if (href.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            href.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return new NetworkImageLoadStrategy();

        // Все інше - файлова стратегія
        return new FileImageLoadStrategy();
    }
}