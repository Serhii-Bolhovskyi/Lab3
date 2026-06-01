namespace Lab_3.Decorator;

public abstract class InventoryDecorator : IHero
{
    protected readonly IHero _hero;

    protected InventoryDecorator(IHero hero)
    {
        _hero = hero;
    }
    
    public virtual string Name    => _hero.Name;
    public virtual int    Attack  => _hero.Attack;
    public virtual int    Defense => _hero.Defense;

    public abstract string GetDescription();
}