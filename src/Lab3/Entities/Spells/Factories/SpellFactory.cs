namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells.Factories;

public sealed class SpellFactory : ISpellFactory
{
    private readonly SpellCreationKey _key = new();

    internal SpellFactory(SpellCreationKey key)
    {
        _key = key;
    }

    public EndurancePotion CreateEndurancePotion()
    {
        return new EndurancePotion(_key);
    }

    public AmuletOfProtection CreateAmulet()
    {
        return new AmuletOfProtection(_key);
    }

    public MagicMirror CreateMagicMirror()
    {
        return new MagicMirror(_key);
    }

    public StrengthPotion CreateStrengthPotion()
    {
        return new StrengthPotion(_key);
    }
}