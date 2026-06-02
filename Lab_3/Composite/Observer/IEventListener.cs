namespace Lab_3.Composite.Observer;

public interface IEventListener
{
    void HandleEvent(string eventType, LightElementNode sender);
}