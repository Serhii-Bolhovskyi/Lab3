namespace Lab_3.Composite.State;

public class InsertedState : IDomState
{
    public string Name => "Inserted";

    public void Insert(LightElementNode context) =>
        Console.WriteLine($"  [{Name}] <{context.TagName}> вже у DOM — повторна вставка ігнорується.");

    public void Remove(LightElementNode context)
    {
        Console.WriteLine($"  [{Name}] <{context.TagName}> видаляється з DOM...");
        context.SetState(new RemovedState());
    }

    public void Update(LightElementNode context, string newClass)
    {
        context.AddClassInternal(newClass);
        Console.WriteLine($"  [{Name}] <{context.TagName}> клас '{newClass}' застосовано миттєво (live DOM).");
    }
}