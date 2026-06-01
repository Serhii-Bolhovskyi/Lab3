using Lab_3.Composite;

namespace Lab_3.Flyweight;

public static class MemoryEstimator
{
    // Оцінюємо через BinaryFormatter-подібний підхід:
    // рахуємо кількість об'єктів × середній розмір
    public static long EstimateNaiveBytes(List<LightNode> nodes)
    {
        // LightElementNode: ~120 байт (поля + списки + рядки)
        // LightTextNode:    ~50  байт
        // string (середня): ~80  байт
        long total = 0;
        foreach (var n in nodes)
        {
            if (n is LightElementNode el)
            {
                total += 120; // сам елемент
                total += 50;  // LightTextNode всередині
                total += el.ChildCount * 8;   // посилання у списку
                // рядок тексту (середній ~40 символів × 2 байти UTF-16 + overhead)
                total += 88;
                // tagName string
                total += 30;
            }
        }
        return total;
    }

    public static long EstimateFlyweightBytes(List<LightNode> nodes, int cachedFlyweights)
    {
        // FlyweightHtmlNode: ~32 байти (посилання на fw + посилання на рядок)
        // Сам flyweight:     ~60 байт — але він ОДИН на всі вузли того типу
        long perNode    = nodes.Count * 32L;
        long sharedObjs = cachedFlyweights * 60L;
        // рядки тексту — нікуди не діваються
        long strings    = nodes.Count * 88L;
        return perNode + sharedObjs + strings;
    }
}