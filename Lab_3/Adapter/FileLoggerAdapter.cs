namespace Lab_3.Adapter;

public class FileLoggerAdapter : ILogger
{
    private readonly FileWriter _writer;
    
    public FileLoggerAdapter(string filePath)
    {
        _writer = new FileWriter(filePath);
    }

    public void Log(string message)
    {
        _writer.WriteLine($"[{DateTime.Now:HH:mm:ss}] [LOG]   {message}");
    }

    public void Error(string message)
    {
        _writer.WriteLine($"[{DateTime.Now:HH:mm:ss}] [ERROR] {message}");
    }

    public void Warn(string message)
    {
        _writer.WriteLine($"[{DateTime.Now:HH:mm:ss}] [WARN]  {message}");
    }
}