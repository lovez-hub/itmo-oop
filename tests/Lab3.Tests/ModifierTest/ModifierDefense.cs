using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.ModifierTest;

public class ModifierDefense
{
    [Fact]
    public void MagicShield_BlocksFirstDamage()
    {
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();
        int initialHealth = creature.Health.Value;

        creature = new MagicShieldModifer(creature);

        creature.TakeDamage(5);

        Assert.Equal(initialHealth, creature.Health.Value);
    }

    [Fact]
    public void MagicShield_DoesNotBlockSecondDamage()
    {
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();
        int initialHealth = creature.Health.Value;

        creature = new MagicShieldModifer(creature);

        creature.TakeDamage(3);

        creature.TakeDamage(2);

        Assert.Equal(initialHealth - 2, creature.Health.Value);
    }

    [Fact]
    public void MagicShield_BlocksLethalDamage()
    {
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();
        int initialHealth = creature.Health.Value;

        creature = new MagicShieldModifer(creature);

        creature.TakeDamage(100);

        Assert.Equal(initialHealth, creature.Health.Value);
        Assert.True(creature.Health.Value > 0);
    }

    [Fact]
    public void MagicShield_MultipleAttacksAfterShieldBreaks()
    {
        var factory = new AngryFighterFactory();
        ICreature creature = factory.CreateCreature();
        int initialHealth = creature.Health.Value;

        creature = new MagicShieldModifer(creature);

        creature.TakeDamage(2);
        creature.TakeDamage(1);
        creature.TakeDamage(2);

        Assert.Equal(initialHealth - 3, creature.Health.Value);
    }

    [Fact]
    public void MagicShield_BlocksZeroDamage()
    {
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();
        int initialHealth = creature.Health.Value;

        creature = new MagicShieldModifer(creature);

        creature.TakeDamage(0);
        creature.TakeDamage(3);

        Assert.Equal(initialHealth - 3, creature.Health.Value);
    }

    [Fact]
    public void MagicShield_WorksInCombat()
    {
        var attackerFactory = new CombatAnalystFactory();
        var defenderFactory = new AngryFighterFactory();

        ICreature attacker = attackerFactory.CreateCreature();
        ICreature defender = defenderFactory.CreateCreature();

        int initialHealth = defender.Health.Value;
        defender = new MagicShieldModifer(defender);

        attacker.Attack(defender);
        Assert.Equal(initialHealth, defender.Health.Value);

        attacker.Attack(defender);
        Assert.Equal(initialHealth - 4, defender.Health.Value);
    }

    [Fact]
    public void MagicShield_Clone_HasActiveShield()
    {
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();
        creature = new MagicShieldModifer(creature);

        ICreature clone = creature.Clone();
        int cloneInitialHealth = clone.Health.Value;

        creature.TakeDamage(5);
        creature.TakeDamage(2);

        clone.TakeDamage(5);
        Assert.Equal(cloneInitialHealth, clone.Health.Value);
    }

    [Fact]
    public void ClonePreservesSpentShield()
    {
        var shielded = new MagicShieldModifer(new CombatAnalystFactory().CreateCreature());
        shielded.TakeDamage(1);
        ICreature copy = shielded.Clone();
        copy.TakeDamage(1);
        Assert.Equal(shielded.Health.Value - 1, copy.Health.Value);
    }
}
