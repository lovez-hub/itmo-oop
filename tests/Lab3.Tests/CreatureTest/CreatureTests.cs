using Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.CreatureTest;

public class CreatureTests
{
    [Fact]
    public void TakeDamageTest()
    {
        var creatureFactory = new CombatAnalystFactory();
        ICreature creature = creatureFactory.CreateCreature();
        int initialHealth = creature.Health.Value;
        int damageAmount = 1;

        creature.TakeDamage(damageAmount);

        Assert.Equal(initialHealth - damageAmount, creature.Health.Value);
    }

    [Fact]
    public void AttackTest()
    {
        var creatureFactory = new AngryFighterFactory();

        ICreature creature = creatureFactory.CreateCreature();
        ICreature creatureAttacker = creatureFactory.CreateCreature();
        int initialHealth = creature.Health.Value;
        int damageAmount = creatureAttacker.Damage.Value;

        creatureAttacker.Attack(creature);
        Assert.Equal(initialHealth - damageAmount, creature.Health.Value);
    }

    [Fact]
    public void AttackTest_ZeroDamage()
    {
        var attackerFactory = new CombatAnalystBuilderFactory();
        var defenderFactory = new AngryFighterFactory();
        ICreature attacker = attackerFactory.CreateBuilder().WithDamage(0).Build();
        ICreature defender = defenderFactory.CreateCreature();
        int initialHealth = defender.Health.Value;

        attacker.Attack(defender);
        Assert.Equal(initialHealth, defender.Health.Value);
    }

    [Fact]
    public void AttackTest_KillsCreature()
    {
        var attackerFactory = new CombatAnalystFactory();
        var defenderFactory = new CombatAnalystFactory();

        ICreature attacker = attackerFactory.CreateCreature();
        ICreature defender = defenderFactory.CreateCreature();

        attacker.Attack(defender);

        Assert.True(defender.Health.Value <= 0);
    }

    [Fact]
    public void Clone_CreatesIndependentCopy()
    {
        var factory = new CombatAnalystFactory();
        ICreature original = factory.CreateCreature();

        ICreature clone = original.Clone();

        clone.TakeDamage(2);

        Assert.NotEqual(original.Health.Value, clone.Health.Value);
    }
}