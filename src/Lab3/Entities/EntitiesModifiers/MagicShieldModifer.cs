using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers;

public class MagicShieldModifer : CreatureModifer
{
    private bool _shieldActive = true;

    public MagicShieldModifer(ICreature creature) : base(creature) { }

    public override void TakeDamage(int amount)
    {
        if (_shieldActive)
        {
            _shieldActive = false;
            return;
        }

        Creature.TakeDamage(amount);
    }

    public override ICreature Clone()
    {
        return new MagicShieldModifer(Creature.Clone())
        {
            _shieldActive = _shieldActive,
        };
    }
}