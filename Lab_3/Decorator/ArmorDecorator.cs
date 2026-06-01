namespace Lab_3.Decorator;

public class ArmorDecorator : InventoryDecorator
{
    private readonly string _armorName;
    private readonly int _bonusDefense;

    public ArmorDecorator(IHero hero, string armorName, int bonusDefense)
        : base(hero)
    {
        _armorName    = armorName;
        _bonusDefense = bonusDefense;
    }
    
    public override int Defense => _hero.Defense + _bonusDefense;

    public override string GetDescription() =>
        $"{_hero.GetDescription()}\n  + Броня: {_armorName} (Захист +{_bonusDefense})";
}