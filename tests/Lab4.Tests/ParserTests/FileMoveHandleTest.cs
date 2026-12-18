using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class FileMoveHandleTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly FileMoveCommandHandler _handler;

    public FileMoveHandleTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _handler = new FileMoveCommandHandler(_mockFileSystem);
    }

    [Fact]
    public void Handle_FileMoveWithSourceAndDestination_ShouldCallFileSystemFileMove()
    {
        string command = "file";
        string[] args = { "move", "/source/file.txt", "/dest/folder" };

        _mockFileSystem.FileMove(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("File moved"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).FileMove("/source/file.txt", "/dest/folder");
    }

    [Fact]
    public void Handle_FileMoveWithRelativePaths_ShouldPassRelativePaths()
    {
        string command = "file";
        string[] args = { "move", "file.txt", "../backup" };

        _mockFileSystem.FileMove(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("File moved"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1).FileMove("file.txt", "../backup");
    }

    [Fact]
    public void Handle_NonFileCommand_ShouldCallNext()
    {
        string command = "tree";
        string[] args = { "move", "file.txt", "dest" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }

    [Theory]
    [InlineData("FILE", "MOVE")]
    [InlineData("File", "Move")]
    [InlineData("file", "MOVE")]
    public void Handle_FileMoveCaseInsensitive_ShouldWork(string cmd, string subCmd)
    {
        string[] args = { subCmd, "source.txt", "dest/" };

        _mockFileSystem.FileMove(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("File moved"));

        OperationResult result = _handler.Handle(cmd, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).FileMove("source.txt", "dest/");
    }

    [Fact]
    public void Handle_FileMoveWithSpacesInPaths_ShouldHandleCorrectly()
    {
        string command = "file";
        string[] args = { "move", "/path/with spaces/file.txt", "/dest/with spaces" };

        _mockFileSystem.FileMove(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("File moved"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1).FileMove("/path/with spaces/file.txt", "/dest/with spaces");
    }
}