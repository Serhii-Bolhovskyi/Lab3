using System.Text.RegularExpressions;

namespace Lab_3.Proxy;

public class SmartTextReaderLocker : ISmartTextReader
{
    private readonly ISmartTextReader _reader;
    private readonly Regex _lockedPattern;

    public SmartTextReaderLocker(ISmartTextReader reader, string regexPattern)
    {
        _reader        = reader;
        _lockedPattern = new Regex(regexPattern, RegexOptions.IgnoreCase);
    }

    public char[][] Read(string filePath)
    {
        if (_lockedPattern.IsMatch(filePath))
        {
            Console.WriteLine($"Access denied! File '{filePath}' matches locked pattern.");
            return Array.Empty<char[]>();
        }

        return _reader.Read(filePath);
    }
}