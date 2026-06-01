namespace Lab_3.Proxy;

public class SmartTextChecker : ISmartTextReader
{
    private readonly ISmartTextReader _reader;

    public SmartTextChecker(ISmartTextReader reader)
    {
        _reader = reader;
    }

    public char[][] Read(string filePath)
    {
        Console.WriteLine($"[LOG] Opening file: '{filePath}'");

        char[][] result;
        try
        {
            result = _reader.Read(filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LOG] Error reading file: {ex.Message}");
            throw;
        }

        Console.WriteLine($"[LOG] File read successfully.");
        Console.WriteLine($"[LOG] Closing file: '{filePath}'");

        int totalChars = result.Sum(line => line.Length);
        Console.WriteLine($"[LOG] Total lines  : {result.Length}");
        Console.WriteLine($"[LOG] Total symbols: {totalChars}");

        return result;
    }
}