namespace Lab_3.Composite;

public class LoggingImageNode : LightElementNode
{
    public LoggingImageNode(string src, string alt)
        : base("img", DisplayType.Inline, ClosingType.Single,
            new[] { "loaded-image" })
    {
        Src = src;
        Alt = alt;
    }

    public string Src { get; }
    public string Alt { get; }
    
    protected override void OnStylesApplied()
    {
        base.OnStylesApplied();
        Console.WriteLine($" Додатково: lazy-loading увімкнено для '{Src}'");
    }

    protected override void OnInserted()
    {
        base.OnInserted();
        Console.WriteLine($" Зображення '{Src}' (alt=\"{Alt}\") готове до показу.");
    }
}