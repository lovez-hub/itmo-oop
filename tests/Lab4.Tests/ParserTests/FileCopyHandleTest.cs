using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class FileCopyHandleTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly FileCopyCommandHandler _handler;

    public FileCopyHandleTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _handler = new FileCopyCommandHandler(_mockFileSystem);
    }

    [Fact]
    public void Handle_FileCopyWithSourceAndDestination_ShouldCallFileSystemFileCopy()
    {
        string command = "file";
        string[] args = { "copy", "/source/file.txt", "/dest/folder" };

        _mockFileSystem.FileCopy(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("File copied"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).FileCopy("/source/file.txt", "/dest/folder");
    }

    [Fact]
    public void Handle_FileCopyWithRelativePaths_ShouldPassRelativePaths()
    {
        string command = "file";
        string[] args = { "copy", "file.txt", "../backup" };

        _mockFileSystem.FileCopy(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("File copied"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1).FileCopy("file.txt", "../backup");
    }

    [Fact]
    public void Handle_NonFileCommand_ShouldCallNext()
    {
        string command = "tree";
        string[] args = { "copy", "file.txt", "dest" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }

    [Theory]
    [InlineData("FILE", "COPY")]
    [InlineData("File", "Copy")]
    [InlineData("file", "COPY")]
    public void Handle_FileCopyCaseInsensitive_ShouldWork(string cmd, string subCmd)
    {
        string[] args = { subCmd, "source.txt", "dest/" };

        _mockFileSystem.FileCopy(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("File copied"));

        OperationResult result = _handler.Handle(cmd, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).FileCopy("source.txt", "dest/");
    }

    [Fact]
    public void Handle_FileCopyToSameLocation_ShouldStillCallFileSystem()
    {
        string command = "file";
        string[] args = { "copy", "/path/file.txt", "/path" };

        _mockFileSystem.FileCopy(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new OperationResult.Success("File copied"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1).FileCopy("/path/file.txt", "/path");
    }
}