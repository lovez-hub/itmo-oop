using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.ModifierTest;

public class ModifierAttack
{
    [Fact]
    public void ApplyModifierTest_MasterAttack()
    {
        var attackerFactory = new CombatAnalystFactory();
        var defenderFactory = new AngryFighterFactory();

        ICreature attacker = attackerFactory.CreateCreature();
        ICreature defender = defenderFactory.CreateCreature();

        var modifier = new ApplyMasterAttackModifier();
        attacker = modifier.ApplyModifer(attacker);

        int initialHealth = defender.Health.Value;
        int expectedDamage = attacker.Damage.Value * 4;

        attacker.Attack(defender);

        Assert.Equal(initialHealth - expectedDamage, defender.Health.Value);
        Assert.Equal(-2, defender.Health.Value);
    }
}