namespace Lab_3.Composite.Observer;

public class LogListener : IEventListener
{
    public void HandleEvent(string eventType, LightElementNode sender)
    {
        Console.WriteLine($" [LOG] Подія '{eventType}' спрацювала на " +
                          $"<{sender.TagName}> о {DateTime.Now:HH:mm:ss}");
    }
}