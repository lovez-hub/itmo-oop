namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells.Factories;

public interface ISpellFactory
{
    EndurancePotion CreateEndurancePotion();

    AmuletOfProtection CreateAmulet();

    MagicMirror CreateMagicMirror();

    StrengthPotion CreateStrengthPotion();
}