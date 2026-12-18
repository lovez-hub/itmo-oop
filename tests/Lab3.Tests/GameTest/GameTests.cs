using Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.ResultType;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.GameTest;

public class GameTests
{
    [Fact]
    public void FullGameScenario_PlayerPreparesAndFights()
    {
        var player1Board = new Board();
        var combatAnalystFactory = new CombatAnalystFactory();
        var angryFighterFactory = new AngryFighterFactory();

        ICreature analyst = combatAnalystFactory.CreateCreature();
        ICreature fighter = angryFighterFactory.CreateCreature();

        player1Board.AddCreature(analyst);
        player1Board.AddCreature(fighter);

        StrengthPotion strengthPotion = player1Board.Spells.CreateStrengthPotion();
        EndurancePotion endurancePotion = player1Board.Spells.CreateEndurancePotion();

        player1Board.ApplySpell(strengthPotion, 0);
        player1Board.ApplySpell(endurancePotion, 1);

        var player2Board = new Board();
        player2Board.AddCreature(combatAnalystFactory.CreateCreature());
        player2Board.AddCreature(angryFighterFactory.CreateCreature());

        var fight = new Fight(player1Board, player2Board);
        FightResult result = fight.StartFight();

        Assert.True(result is FightResult.Win);
    }

    [Fact]
    public void MaxCreaturesScenario_CannotAddMoreThan7()
    {
        var board = new Board();
        var factory = new CombatAnalystFactory();

        for (int i = 0; i < 7; i++)
        {
            board.AddCreature(factory.CreateCreature());
        }

        Assert.Equal(7, board.GetAllCreatures().Count);

        Assert.Throws<InvalidOperationException>(() =>
            board.AddCreature(factory.CreateCreature()));
    }

    [Fact]
    public void EmptyBoardScenario_ReturnsNullForAttackerAndDefender()
    {
        var board = new Board();

        Assert.Null(board.GetAttacker());
        Assert.Null(board.GetDefender());
    }

    [Fact]
    public void AllDeadCreaturesScenario_NoAttackerOrDefender()
    {
        var board = new Board();
        var factory = new CombatAnalystFactory();

        ICreature creature1 = factory.CreateCreature();
        ICreature creature2 = factory.CreateCreature();

        board.AddCreature(creature1);
        board.AddCreature(creature2);

        board.GetCreature(0).TakeDamage(100);
        board.GetCreature(1).TakeDamage(100);

        Assert.Null(board.GetAttacker());
        Assert.Null(board.GetDefender());
    }

    [Fact]
    public void FightScenario_Player1Wins()
    {
        var player1Board = new Board();
        var player2Board = new Board();

        var strongFactory = new MasterOfAmuletsFactory();
        var weakFactory = new CombatAnalystBuilderFactory();

        player1Board.AddCreature(strongFactory.CreateCreature());

        ICreature weakCreature = weakFactory.CreateBuilder()
            .WithHealth(1)
            .WithDamage(1)
            .Build();
        player2Board.AddCreature(weakCreature);

        var fight = new Fight(player1Board, player2Board);
        FightResult result = fight.StartFight();

        Assert.IsType<FightResult.Win>(result);
    }

    [Fact]
    public void FightScenario_Draw()
    {
        var player1Board = new Board();
        var player2Board = new Board();

        var builderFactory = new CombatAnalystBuilderFactory();

        ICreature noAttack1 = builderFactory.CreateBuilder()
            .WithHealth(10)
            .WithDamage(0)
            .Build();

        ICreature noAttack2 = builderFactory.CreateBuilder()
            .WithHealth(10)
            .WithDamage(0)
            .Build();

        player1Board.AddCreature(noAttack1);
        player2Board.AddCreature(noAttack2);

        var fight = new Fight(player1Board, player2Board);
        FightResult result = fight.StartFight();

        Assert.IsType<FightResult.Draw>(result);
    }
}