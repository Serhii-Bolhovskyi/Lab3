namespace Lab_3.Decorator;

public class Mage : IHero
{
    public string Name => "Маг";
    public int Attack => 20;
    public int Defense => 5;

    public string GetDescription() =>
        $"[{Name}] Атака: {Attack} | Захист: {Defense}";
}