using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

internal abstract class CreatureBuilderBase : ICreatureBuilder
{
    private readonly List<IApplyModifier> _modifiers = new();

    protected int Health { get; private set; }

    protected int Damage { get; private set; }

    protected IEnumerable<IApplyModifier> Modifiers => _modifiers;

    protected CreatureBuilderBase(int defaultHealth, int defaultDamage)
    {
        Health = defaultHealth;
        Damage = defaultDamage;
    }

    public ICreatureBuilder WithHealth(int health)
    {
        Health = health;
        return this;
    }

    public ICreatureBuilder WithDamage(int damage)
    {
        Damage = damage;
        return this;
    }

    public ICreatureBuilder WithModifier(IApplyModifier modifier)
    {
        _modifiers.Add(modifier);
        return this;
    }

    public abstract ICreature Build();
}