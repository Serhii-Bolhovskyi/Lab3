namespace Lab_3.Composite.Strategy;

public class NetworkImageLoadStrategy : IImageLoadStrategy
{
    public byte[] Load(string href)
    {
        Console.WriteLine($" [NetworkStrategy] Завантаження з мережі: '{href}'");

        try
        {
            using var client = new System.Net.Http.HttpClient();
          
            byte[] data = client.GetByteArrayAsync(href).GetAwaiter().GetResult();
            Console.WriteLine($" [NetworkStrategy] Успішно завантажено {data.Length} байт.");
            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($" [NetworkStrategy] Помилка завантаження: {ex.Message}");
            return Array.Empty<byte>();
        }
    }
}