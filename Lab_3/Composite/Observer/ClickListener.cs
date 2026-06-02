namespace Lab_3.Composite.Observer;

public class ClickListener : IEventListener
{
    private readonly string _name;

    public ClickListener(string name) { _name = name; }

    public void HandleEvent(string eventType, LightElementNode sender)
    {
        Console.WriteLine($" [ClickListener:{_name}] '{eventType}' на <{sender.TagName}>");
    }
}
