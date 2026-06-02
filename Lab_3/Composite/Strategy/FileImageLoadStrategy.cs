namespace Lab_3.Composite.Strategy;

public class FileImageLoadStrategy : IImageLoadStrategy
{
    public byte[] Load(string href)
    {
        Console.WriteLine($" [FileStrategy] Завантаження з файлової системи: '{href}'");

        if (!File.Exists(href))
        {
            Console.WriteLine($" [FileStrategy] Файл не знайдено: '{href}'");
            return Array.Empty<byte>();
        }

        byte[] data = File.ReadAllBytes(href);
        Console.WriteLine($" [FileStrategy] Успішно завантажено {data.Length} байт.");
        return data;
    }
}