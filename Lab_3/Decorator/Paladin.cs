namespace Lab_3.Decorator;

public class Paladin : IHero
{
    public string Name => "Паладін";
    public int Attack => 12;
    public int Defense => 15;

    public string GetDescription() =>
        $"[{Name}] Атака: {Attack} | Захист: {Defense}";
}