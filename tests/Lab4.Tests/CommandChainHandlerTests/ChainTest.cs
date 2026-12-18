using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.CommandHandlerFactory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.CommandChainHandlerTests;

public class ChainTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly IModeFactory _mockModeFactory;
    private readonly IMode _mockMode;
    private readonly CommandHandlerServiceFactory _factory;

    public ChainTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _mockModeFactory = Substitute.For<IModeFactory>();
        _mockMode = Substitute.For<IMode>();

        _mockModeFactory.CreateMode(Arg.Any<string>()).Returns(_mockMode);

        _factory = new CommandHandlerServiceFactory(_mockFileSystem, _mockModeFactory);
    }

    [Fact]
    public void Handle_ConnectCommand_ShouldBeRecognizedAndExecuted()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.Connect(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.Success("Connected"));

        OperationResult result = chain.Handle("connect", "/test/path");

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).Connect("/test/path", _mockMode);
    }

    [Fact]
    public void Handle_DisconnectCommand_ShouldBeRecognizedAndExecuted()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.Disconnect()
            .Returns(new OperationResult.Success("Disconnected"));

        OperationResult result = chain.Handle("disconnect");

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).Disconnect();
    }

    [Fact]
    public void Handle_TreeGoToCommand_ShouldBeRecognizedAndExecuted()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.TreeGoTo(Arg.Any<string>())
            .Returns(new OperationResult.Success("Navigated"));

        OperationResult result = chain.Handle("tree", "goto", "/test");

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).TreeGoTo("/test");
    }

    [Fact]
    public void Handle_TreeListCommand_ShouldBeRecognizedAndExecuted()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.TreeList(Arg.Any<Depth>())
            .Returns(new OperationResult.TreeDisplay("tree"));

        OperationResult result = chain.Handle("tree", "list", "-d", "3");

        Assert.IsType<OperationResult.TreeDisplay>(result);
        _mockFileSystem.Received(1).TreeList(Arg.Any<Depth>());
    }

    [Fact]
    public void Handle_FileShowCommand_ShouldBeRecognizedAndExecuted()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.FileShow(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.FileContent("file.txt", "content"));

        OperationResult result = chain.Handle("file", "show", "file.txt");

        Assert.IsType<OperationResult.FileContent>(result);
        _mockFileSystem.Received(1).FileShow("file.txt", _mockMode);
    }

    [Fact]
    public void Handle_FileMoveCommand_ShouldBeRecognizedAndExecuted()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.FileMove(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("Moved"));

        OperationResult result = chain.Handle("file", "move", "source.txt", "dest/");

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).FileMove("source.txt", "dest/");
    }

    [Fact]
    public void Handle_FileCopyCommand_ShouldBeRecognizedAndExecuted()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.FileCopy(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("Copied"));

        OperationResult result = chain.Handle("file", "copy", "source.txt", "dest/");

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).FileCopy("source.txt", "dest/");
    }

    [Fact]
    public void Handle_FileDeleteCommand_ShouldBeRecognizedAndExecuted()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.FileDelete(Arg.Any<string>())
            .Returns(new OperationResult.Success("Deleted"));

        OperationResult result = chain.Handle("file", "delete", "file.txt");

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).FileDelete("file.txt");
    }

    [Fact]
    public void Handle_FileRenameCommand_ShouldBeRecognizedAndExecuted()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.FileRename(Arg.Any<string>(), Arg.Any<FileName>())
            .Returns(new OperationResult.Success("Renamed"));

        OperationResult result = chain.Handle("file", "rename", "old.txt", "new.txt");

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1)
            .FileRename(
                "old.txt",
                Arg.Any<FileName>());
    }

    [Fact]
    public void Handle_MultipleCommands_ShouldHandleEachCorrectly()
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.Connect(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.Success("Connected"));
        _mockFileSystem.TreeGoTo(Arg.Any<string>())
            .Returns(new OperationResult.Success("Navigated"));
        _mockFileSystem.Disconnect()
            .Returns(new OperationResult.Success("Disconnected"));

        OperationResult result1 = chain.Handle("connect", "/test");
        Assert.IsType<OperationResult.Success>(result1);

        OperationResult result2 = chain.Handle("tree", "goto", "/other");
        Assert.IsType<OperationResult.Success>(result2);

        OperationResult result3 = chain.Handle("disconnect");
        Assert.IsType<OperationResult.Success>(result3);

        _mockFileSystem.Received(1).Connect("/test", _mockMode);
        _mockFileSystem.Received(1).TreeGoTo("/other");
        _mockFileSystem.Received(1).Disconnect();
    }

    [Theory]
    [InlineData("connect", "/path")]
    [InlineData("CONNECT", "/PATH")]
    [InlineData("Connect", "/Path")]
    [InlineData("CoNnEcT", "/pAtH")]
    public void Handle_CommandsAreCaseInsensitive_ShouldWork(string command, string path)
    {
        ICommandHandlerService chain = _factory.Create();
        _mockFileSystem.Connect(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.Success("Connected"));

        OperationResult result = chain.Handle(command, path);

        Assert.IsType<OperationResult.Success>(result);
    }
}