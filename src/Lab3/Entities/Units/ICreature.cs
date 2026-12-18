using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

public interface ICreature : IPrototype<ICreature>
{
    Health Health { get; }

    Attack Damage { get; }

    void TakeDamage(int amount);

    void Attack(ICreature creature);

    bool CanAttack();

    bool CanDefend();
}