using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.ModsParser;

public class ModeParser
{
    private readonly IModeFactory _factory;

    public ModeParser(IModeFactory factory)
    {
        _factory = factory;
    }

    public IMode ParseMode(string[] args)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i].Equals("-m", StringComparison.OrdinalIgnoreCase))
            {
                return _factory.CreateMode(args[i + 1]);
            }
        }

        return _factory.CreateMode("local");
    }
}