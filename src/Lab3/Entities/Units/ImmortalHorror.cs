using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

public class ImmortalHorror : Creature
{
    private const int DefaultHealth = 4;

    private const int DefaultDamage = 4;

    private bool _hasRevive;

    private ImmortalHorror(int health = DefaultHealth, int damage = DefaultDamage)
        : base(
            new Health(health),
            new Attack(damage))
    { }

    private ImmortalHorror(ImmortalHorror other) : base(other)
    {
        _hasRevive = other._hasRevive;
    }

    public static ICreature Create(int health, int damage) => new ImmortalHorror(health, damage);

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
        if (Health <= 0 && !_hasRevive)
        {
            _hasRevive = true;
            Health = new Health(1);
        }
    }

    public override ICreature Clone()
    {
        return new ImmortalHorror(this);
    }
}