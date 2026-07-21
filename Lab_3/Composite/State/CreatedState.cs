namespace Lab_3.Composite.State;

public class CreatedState : IDomState
{
    public string Name => "Created";

    public void Insert(LightElementNode context)
    {
        Console.WriteLine($"  [{Name}] <{context.TagName}> вставляється у DOM...");
        context.SetState(new InsertedState());
    }

    public void Remove(LightElementNode context) =>
        Console.WriteLine($"  [{Name}] Неможливо видалити — елемент ще не вставлено.");

    public void Update(LightElementNode context, string newClass) =>
        Console.WriteLine($"  [{Name}] Стилі можна задавати, але елемент ще не в DOM.");
}