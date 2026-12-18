using Itmo.ObjectOrientedProgramming.Lab3.Entities;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.SpellTest;

public class SpellTests
{
    [Fact]
    public void EndurancePotion_IncreasesHealth()
    {
        var board = new Board();
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();
        int initialHealth = creature.Health.Value;

        board.AddCreature(creature);

        EndurancePotion potion = board.Spells.CreateEndurancePotion();
        board.ApplySpell(potion, 0);

        ICreature updatedCreature = board.GetCreature(0);
        Assert.Equal(initialHealth + 5, updatedCreature.Health.Value);
    }

    [Fact]
    public void StrengthPotion_IncreasesDamage()
    {
        var board = new Board();
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();
        int initialDamage = creature.Damage.Value;

        board.AddCreature(creature);

        StrengthPotion potion = board.Spells.CreateStrengthPotion();
        board.ApplySpell(potion, 0);

        ICreature updatedCreature = board.GetCreature(0);
        Assert.Equal(initialDamage + 5, updatedCreature.Damage.Value);
    }

    [Fact]
    public void AmuletOfProtection_AppliesMagicShield()
    {
        var board = new Board();
        var factory = new AngryFighterFactory();
        ICreature creature = factory.CreateCreature();
        int initialHealth = creature.Health.Value;

        board.AddCreature(creature);

        AmuletOfProtection amulet = board.Spells.CreateAmulet();
        board.ApplySpell(amulet, 0);

        ICreature protectedCreature = board.GetCreature(0);
        protectedCreature.TakeDamage(5);
        Assert.Equal(initialHealth, protectedCreature.Health.Value);

        protectedCreature.TakeDamage(2);
        Assert.Equal(initialHealth - 2, protectedCreature.Health.Value);
    }

    [Fact]
    public void MagicMirror_SwapsHealthAndDamage()
    {
        var board = new Board();
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();

        int initialHealth = creature.Health.Value;
        int initialDamage = creature.Damage.Value;

        board.AddCreature(creature);

        MagicMirror mirror = board.Spells.CreateMagicMirror();
        board.ApplySpell(mirror, 0);

        ICreature swappedCreature = board.GetCreature(0);
        Assert.Equal(initialDamage, swappedCreature.Health.Value);
        Assert.Equal(initialHealth, swappedCreature.Damage.Value);
    }

    [Fact]
    public void MultipleSpells_CanBeAppliedToSameCreature()
    {
        var board = new Board();
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();

        int initialHealth = creature.Health.Value;
        int initialDamage = creature.Damage.Value;

        board.AddCreature(creature);

        EndurancePotion endurance = board.Spells.CreateEndurancePotion();
        StrengthPotion strength = board.Spells.CreateStrengthPotion();

        board.ApplySpell(endurance, 0);
        board.ApplySpell(strength, 0);

        ICreature buffedCreature = board.GetCreature(0);
        Assert.Equal(initialHealth + 5, buffedCreature.Health.Value);
        Assert.Equal(initialDamage + 5, buffedCreature.Damage.Value);
    }

    [Fact]
    public void Spells_AppliedOnBoard_DoNotAffectOriginalCreature()
    {
        var factory = new CombatAnalystFactory();
        ICreature originalCreature = factory.CreateCreature();

        int originalHealth = originalCreature.Health.Value;
        int originalDamage = originalCreature.Damage.Value;

        var board = new Board();
        board.AddCreature(originalCreature);

        EndurancePotion endurance = board.Spells.CreateEndurancePotion();
        StrengthPotion strength = board.Spells.CreateStrengthPotion();

        board.ApplySpell(endurance, 0);
        board.ApplySpell(strength, 0);

        Assert.Equal(originalHealth, originalCreature.Health.Value);
        Assert.Equal(originalDamage, originalCreature.Damage.Value);

        ICreature boardCreature = board.GetCreature(0);
        Assert.Equal(originalHealth + 5, boardCreature.Health.Value);
        Assert.Equal(originalDamage + 5, boardCreature.Damage.Value);
    }

    [Fact]
    public void MagicMirror_TwiceRestoresOriginalStats()
    {
        var board = new Board();
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();

        int initialHealth = creature.Health.Value;
        int initialDamage = creature.Damage.Value;

        board.AddCreature(creature);

        MagicMirror mirror1 = board.Spells.CreateMagicMirror();
        MagicMirror mirror2 = board.Spells.CreateMagicMirror();

        board.ApplySpell(mirror1, 0);
        board.ApplySpell(mirror2, 0);

        ICreature finalCreature = board.GetCreature(0);
        Assert.Equal(initialHealth, finalCreature.Health.Value);
        Assert.Equal(initialDamage, finalCreature.Damage.Value);
    }

    [Fact]
    public void AmuletOfProtection_CanBeAppliedMultipleTimes()
    {
        var board = new Board();
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();
        int initialHealth = creature.Health.Value;

        board.AddCreature(creature);

        AmuletOfProtection amulet1 = board.Spells.CreateAmulet();
        AmuletOfProtection amulet2 = board.Spells.CreateAmulet();

        board.ApplySpell(amulet1, 0);
        board.ApplySpell(amulet2, 0);

        ICreature protectedCreature = board.GetCreature(0);

        protectedCreature.TakeDamage(3);
        Assert.Equal(initialHealth, protectedCreature.Health.Value);

        protectedCreature.TakeDamage(3);
        Assert.Equal(initialHealth, protectedCreature.Health.Value);

        protectedCreature.TakeDamage(2);
        Assert.Equal(initialHealth - 2, protectedCreature.Health.Value);
    }

    [Fact]
    public void CombinedSpells_MirrorAndBuffs()
    {
        var board = new Board();
        var factory = new CombatAnalystFactory();
        ICreature creature = factory.CreateCreature();

        board.AddCreature(creature);

        StrengthPotion strength = board.Spells.CreateStrengthPotion();
        EndurancePotion endurance = board.Spells.CreateEndurancePotion();
        MagicMirror mirror = board.Spells.CreateMagicMirror();
        ICreature finalCreature = board.GetCreature(0);

        board.ApplySpell(strength, 0);
        board.ApplySpell(endurance, 0);
        board.ApplySpell(mirror, 0);

        Assert.Equal(7, finalCreature.Health.Value);
        Assert.Equal(9, finalCreature.Damage.Value);
    }
}