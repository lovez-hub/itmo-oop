using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.TreeCommandsHandler;

public class TreeListCommandHandler : CommandHandlerBase
{
    private readonly IFileSystem _fileSystem;

    public TreeListCommandHandler(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public override OperationResult Handle(string command, params string[] args)
    {
        if (!command.Equals("tree", StringComparison.OrdinalIgnoreCase) ||
            !args[0].Equals("list", StringComparison.OrdinalIgnoreCase))
        {
            return CallNext(command, args);
        }

        int depth = ParseDepthValue(args);
        return new TreeListCommand(_fileSystem, new Depth(depth)).Execute();
    }

    private static int ParseDepthValue(string[] args)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i].Equals("-d", StringComparison.OrdinalIgnoreCase)
                && int.TryParse(args[i + 1], out int depth))
            {
                return depth;
            }
        }

        return 1;
    }
}