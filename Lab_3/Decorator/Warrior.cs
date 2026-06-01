namespace Lab_3.Decorator;

public class Warrior : IHero
{
    public string Name => "Воїн";
    public int Attack => 15;
    public int Defense => 10;

    public string GetDescription() =>
        $"[{Name}] Атака: {Attack} | Захист: {Defense}";
}
