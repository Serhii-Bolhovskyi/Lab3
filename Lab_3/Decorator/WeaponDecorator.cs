namespace Lab_3.Decorator;

public class WeaponDecorator : InventoryDecorator
{
    private readonly string _weaponName;
    private readonly int _bonusAttack;

    public WeaponDecorator(IHero hero, string weaponName, int bonusAttack)
        : base(hero)
    {
        _weaponName  = weaponName;
        _bonusAttack = bonusAttack;
    }
    
    public override int Attack => _hero.Attack + _bonusAttack;

    public override string GetDescription() =>
        $"{_hero.GetDescription()}\n  + Зброя: {_weaponName} (Атака +{_bonusAttack})";
}
