namespace Lab_3.Composite.Observer;

public class MouseOverListener : IEventListener
{
    private readonly string _name;

    public MouseOverListener(string name) { _name = name; }

    public void HandleEvent(string eventType, LightElementNode sender)
    {
        Console.WriteLine($" [MouseOverListener:{_name}] '{eventType}' на <{sender.TagName}>");
    }
}