namespace Lab_3.Decorator;

public class ArtifactDecorator : InventoryDecorator
{
    private readonly string _artifactName;
    private readonly int _bonusAttack;
    private readonly int _bonusDefense;

    public ArtifactDecorator(IHero hero, string artifactName,
        int bonusAttack, int bonusDefense)
        : base(hero)
    {
        _artifactName = artifactName;
        _bonusAttack  = bonusAttack;
        _bonusDefense = bonusDefense;
    }

    public override int Attack  => _hero.Attack  + _bonusAttack;
    public override int Defense => _hero.Defense + _bonusDefense;

    public override string GetDescription() =>
        $"{_hero.GetDescription()}\n  + Артефакт: {_artifactName} " +
        $"(Атака +{_bonusAttack}, Захист +{_bonusDefense})";
}