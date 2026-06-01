using Lab_3.Composite;

namespace Lab_3.Flyweight;

public static class FlyweightFactory
{
    private static readonly Dictionary<string, ElementTypeFlyweight> _cache = new();

    public static ElementTypeFlyweight Get(string tag, DisplayType d, ClosingType c)
    {
        string key = $"{tag}|{d}|{c}";
        if (!_cache.TryGetValue(key, out var fw))
        {
            fw = new ElementTypeFlyweight(tag, d, c);
            _cache[key] = fw;
        }
        return fw;
    }

    public static int CachedCount => _cache.Count;

    public static void PrintStats()
    {
        Console.WriteLine($"[FlyweightFactory] Унікальних шаблонів у кеші: {_cache.Count}");
        foreach (var kv in _cache)
            Console.WriteLine($"  '{kv.Key}'");
    }
}