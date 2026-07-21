namespace Lab_3.Composite.State;

public class RemovedState : IDomState
{
    public string Name => "Removed";

    public void Insert(LightElementNode context) =>
        Console.WriteLine($"  [{Name}] <{context.TagName}> видалений елемент не можна вставити повторно.");

    public void Remove(LightElementNode context) =>
        Console.WriteLine($"  [{Name}] <{context.TagName}> вже видалений.");

    public void Update(LightElementNode context, string newClass) =>
        Console.WriteLine($"  [{Name}] Неможливо змінити стилі видаленого елемента.");
}