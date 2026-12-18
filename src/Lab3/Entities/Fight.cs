using Itmo.ObjectOrientedProgramming.Lab3.Entities.ResultType;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities;

public class Fight : IFight
{
    private readonly Board _player1;

    private readonly Board _player2;

    public Fight(Board player1, Board player2)
    {
        _player1 = player1;
        _player2 = player2;
    }

    public FightResult StartFight()
    {
        Board player1 = _player1.Clone();
        Board player2 = _player2.Clone();
        bool isPlayer1Turn = true;
        while (true)
        {
            ICreature? attacker = player1.GetAttacker();
            ICreature? defender = player2.GetDefender();
            if (attacker is not null && defender is not null)
            {
                attacker.Attack(defender);
                SwapPlayers(ref player1, ref player2);
                isPlayer1Turn = !isPlayer1Turn;
                continue;
            }

            if (attacker is not null && defender is null)
            {
                return isPlayer1Turn
                    ? new FightResult.Win("Player 1 wins!")
                    : new FightResult.Win("Player 2 wins!");
            }

            if (attacker is null && player2.GetAttacker() is null)
            {
                return new FightResult.Draw();
            }

            SwapPlayers(ref player1, ref player2);
            isPlayer1Turn = !isPlayer1Turn;
        }
    }

    private static void SwapPlayers(ref Board player1, ref Board player2)
    {
        (player1, player2) = (player2, player1);
    }
}