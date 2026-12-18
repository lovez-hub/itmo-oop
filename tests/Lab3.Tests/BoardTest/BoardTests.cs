using Itmo.ObjectOrientedProgramming.Lab3.Entities;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.BoardTest;

public class BoardTests
{
    [Fact]
    public void SpellApplyInBoardTest()
    {
        var board = new Board();

        var creatureFactory = new CombatAnalystFactory();
        ICreature creature = creatureFactory.CreateCreature();

        int originalHealth = creature.Health.Value;

        board.AddCreature(creature);

        EndurancePotion endurancePotion = board.Spells.CreateEndurancePotion();
        board.ApplySpell(endurancePotion, 0);

        ICreature boardCreature = board.GetCreature(0);
        ICreature expectedHealth = endurancePotion.ApplySpell(boardCreature);

        Assert.Equal(expectedHealth.Health.Value, boardCreature.Health.Value);

        Assert.Equal(originalHealth, creature.Health.Value);
    }

    [Fact]
    public void GetAttackerTest()
    {
        var board = new Board();
        var creatureFactory = new CombatAnalystFactory();

        ICreature creature = creatureFactory.CreateCreature();
        board.AddCreature(creature);
        ICreature boardCreature = board.GetCreature(0);

        ICreature? attacker = board.GetAttacker();

        Assert.NotNull(attacker);
        Assert.Equal(boardCreature, attacker);
    }

    [Fact]
    public void GetDefenderTest()
    {
        var board = new Board();

        var creatureFactory = new CombatAnalystFactory();
        ICreature creature = creatureFactory.CreateCreature();

        board.AddCreature(creature);
        ICreature boardCreature = board.GetCreature(0);
        ICreature? defender = board.GetDefender();

        Assert.NotNull(defender);
        Assert.Equal(boardCreature, defender);
    }

    [Fact]
    public void CloneTest()
    {
        var board = new Board();
        var creatureFactory = new CombatAnalystFactory();

        board.AddCreature(creatureFactory.CreateCreature());
        board.AddCreature(creatureFactory.CreateCreature());

        Board boardClone = board.Clone();

        Assert.Equal(board.GetAllCreatures().Count, boardClone.GetAllCreatures().Count);

        boardClone.AddCreature(creatureFactory.CreateCreature());
        Assert.NotEqual(board.GetAllCreatures().Count, boardClone.GetAllCreatures().Count);
    }

    [Fact]
    public void AddTest()
    {
        var board = new Board();
        var creatureFactory = new CombatAnalystFactory();
        ICreature creature = creatureFactory.CreateCreature();

        board.AddCreature(creature);

        ICreature addedCreature = board.GetCreature(0);

        Assert.NotSame(creature, addedCreature);

        Assert.Equal(creature.Damage.Value, addedCreature.Damage.Value);
        Assert.Equal(creature.Health.Value, addedCreature.Health.Value);
    }
}