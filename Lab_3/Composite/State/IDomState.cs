namespace Lab_3.Composite.State;

public interface IDomState
{
    string Name { get; }

    void Insert(LightElementNode context);
    void Remove(LightElementNode context);
    void Update(LightElementNode context, string newClass);
}