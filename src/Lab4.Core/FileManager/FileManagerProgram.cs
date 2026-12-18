using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.CommandHandlerFactory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Presentations;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileManager;

public class FileManagerProgram
{
    public ICommandHandlerServiceFactory CommandHandlerFactory { get; }

    public IPresentation Presentation { get; }

    public FileManagerProgram(
        IPresentation presentation,
        ICommandHandlerServiceFactory commandHandlerFactory)
    {
        Presentation = presentation;
        CommandHandlerFactory = commandHandlerFactory;
    }

    public void Run()
    {
        Presentation.ClearScreen();
        Presentation.ShowText("---------------------------\n");
        Presentation.ShowInfo("File Manager started. Available commands: ");
        Presentation.ShowText(" connect [Address] [-m Mode]" +
                              "\n disconnect" +
                              "\n tree goto [Path]" +
                              "\n tree list {-d Depth}" +
                              "\n file show [Path] {-m Mode}" +
                              "\n file move [SourcePath] [DestinationPath]" +
                              "\n file copy [SourcePath] [DestinationPath]" +
                              "\n file delete [Path]" +
                              "\n file rename [Path] [Name]" +
                              "\n exit");
        Presentation.ShowText("\n---------------------------");
        while (true)
        {
            Presentation.ShowText("\n> ");
            string? input = Presentation.ReadInput();
            if (input != null && input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Presentation.ClearScreen();
                break;
            }

            if (string.IsNullOrEmpty(input))
            {
                continue;
            }

            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            ICommandHandlerService commandChain = CommandHandlerFactory.Create();
            string command = parts[0];
            string[] args = parts.Length > 1 ? parts.Skip(1).ToArray() : Array.Empty<string>();
            OperationResult result = commandChain.Handle(command, args);
            switch (result)
            {
                case OperationResult.Success success:
                    Presentation.ShowInfo(result.ToString());
                    break;
                case OperationResult.Failure failure:
                    Presentation.ShowError(result.ToString());
                    break;
                case OperationResult.FileContent fileContent:
                    Presentation.ShowContent(fileContent.Text);
                    Presentation.ShowInfo($"Successfully showed {fileContent.Path}");
                    break;
                case OperationResult.TreeDisplay treeDisplay:
                    Presentation.ShowTree(result.ToString());
                    break;
            }
        }
    }
}