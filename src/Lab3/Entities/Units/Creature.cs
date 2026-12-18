using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

public abstract class Creature : ICreature
{
    public Health Health { get; protected set; }

    public Attack Damage { get; protected set; }

    protected Creature(Health health, Attack damage)
    {
        Health = health;
        Damage = damage;
    }

    protected Creature(Creature other)
    {
        Health = new Health(other.Health.Value);
        Damage = new Attack(other.Damage.Value);
    }

    public virtual void TakeDamage(int amount)
    {
        Health -= amount;
    }

    public virtual void Attack(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature);

        if (!Damage.IsPositive || !Health.IsPositive)
        {
            return;
        }

        creature.TakeDamage(Damage.Value);
    }

    public bool CanAttack()
    {
        return Damage > 0 && Health > 0;
    }

    public bool CanDefend()
    {
        return Health > 0;
    }

    public abstract ICreature Clone();

    internal virtual void IncreaseHealth(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Increase amount cannot be negative", nameof(amount));
        }

        Health += amount;
    }

    internal virtual void IncreaseDamage(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Increase amount cannot be negative", nameof(amount));
        }

        Damage += amount;
    }

    internal virtual void DecreaseHealth(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Decrease amount cannot be negative", nameof(amount));
        }

        Health -= amount;
    }

    internal virtual void DecreaseDamage(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Decrease amount cannot be negative", nameof(amount));
        }

        Damage -= amount;
    }

    internal virtual void SwapHealthAndDamage()
    {
        Health tempHp = Health;
        Health = new Health(Damage.Value);
        Damage = new Attack(tempHp.Value);
    }
}