using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class FileDeleteHandleTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly FileDeleteCommandHandler _handler;

    public FileDeleteHandleTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _handler = new FileDeleteCommandHandler(_mockFileSystem);
    }

    [Fact]
    public void Handle_FileDeleteWithPath_ShouldCallFileSystemFileDelete()
    {
        string command = "file";
        string[] args = { "delete", "/path/to/file.txt" };

        _mockFileSystem.FileDelete(Arg.Any<string>())
            .Returns(new OperationResult.Success("File deleted"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).FileDelete("/path/to/file.txt");
    }

    [Fact]
    public void Handle_FileDeleteWithRelativePath_ShouldPassRelativePath()
    {
        string command = "file";
        string[] args = { "delete", "../temp/file.txt" };

        _mockFileSystem.FileDelete(Arg.Any<string>())
            .Returns(new OperationResult.Success("File deleted"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1).FileDelete("../temp/file.txt");
    }

    [Fact]
    public void Handle_NonFileCommand_ShouldCallNext()
    {
        string command = "tree";
        string[] args = { "delete", "file.txt" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }

    [Theory]
    [InlineData("FILE", "DELETE")]
    [InlineData("File", "Delete")]
    [InlineData("file", "DELETE")]
    public void Handle_FileDeleteCaseInsensitive_ShouldWork(string cmd, string subCmd)
    {
        string[] args = { subCmd, "test.txt" };

        _mockFileSystem.FileDelete(Arg.Any<string>())
            .Returns(new OperationResult.Success("File deleted"));

        OperationResult result = _handler.Handle(cmd, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).FileDelete("test.txt");
    }

    [Fact]
    public void Handle_FileDeleteWithDotPath_ShouldPassDotPath()
    {
        string command = "file";
        string[] args = { "delete", "./file.txt" };

        _mockFileSystem.FileDelete(Arg.Any<string>())
            .Returns(new OperationResult.Success("File deleted"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1).FileDelete("./file.txt");
    }

    [Fact]
    public void Handle_FileWithWrongSubcommand_ShouldCallNext()
    {
        string command = "file";
        string[] args = { "remove", "file.txt" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }
}