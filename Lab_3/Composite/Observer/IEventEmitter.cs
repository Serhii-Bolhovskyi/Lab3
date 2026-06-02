namespace Lab_3.Composite.Observer;

public interface IEventEmitter
{
    void AddEventListener(string eventType, IEventListener listener);
    void RemoveEventListener(string eventType, IEventListener listener);
    void DispatchEvent(string eventType);
}