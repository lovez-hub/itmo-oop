using Itmo.ObjectOrientedProgramming.Lab4.Core.FileManager;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services.Renders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.TreeDisplayConfigs;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.CommandHandlerFactory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Presentations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public static class Program
{
    public static void Main()
    {
        var config = new DefaultDisplayConfig();
        var presentation = new ConsolePresentation();
        var modeFactory = new DefaultModeFactory();
        var treeRender = new TreeRender(config);
        var filesystem = new FileSystem(treeRender);
        var commandFactory = new CommandHandlerServiceFactory(filesystem, modeFactory);
        var program = new FileManagerProgram(presentation, commandFactory);
        program.Run();
    }
}