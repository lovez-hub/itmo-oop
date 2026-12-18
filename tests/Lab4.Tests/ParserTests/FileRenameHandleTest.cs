using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class FileRenameHandleTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly FileRenameCommandHandler _handler;

    public FileRenameHandleTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _handler = new FileRenameCommandHandler(_mockFileSystem);
    }

    [Fact]
    public void Handle_FileRenameWithPathAndName_ShouldCallFileSystemFileRename()
    {
        string command = "file";
        string[] args = { "rename", "/path/to/oldname.txt", "newname.txt" };

        _mockFileSystem.FileRename(Arg.Any<string>(), Arg.Any<FileName>())
            .Returns(new OperationResult.Success("File renamed"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1)
            .FileRename(
                "/path/to/oldname.txt",
                Arg.Is<FileName>(fn => fn.Value == "newname.txt"));
    }

    [Fact]
    public void Handle_FileRenameWithRelativePath_ShouldPassRelativePath()
    {
        string command = "file";
        string[] args = { "rename", "../file.txt", "renamed.txt" };

        _mockFileSystem.FileRename(Arg.Any<string>(), Arg.Any<FileName>())
            .Returns(new OperationResult.Success("File renamed"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1)
            .FileRename(
                "../file.txt",
                Arg.Is<FileName>(fn => fn.Value == "renamed.txt"));
    }

    [Fact]
    public void Handle_NonFileCommand_ShouldCallNext()
    {
        string command = "tree";
        string[] args = { "rename", "file.txt", "new.txt" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }

    [Theory]
    [InlineData("FILE", "RENAME")]
    [InlineData("File", "Rename")]
    [InlineData("file", "RENAME")]
    public void Handle_FileRenameCaseInsensitive_ShouldWork(string cmd, string subCmd)
    {
        string[] args = { subCmd, "old.txt", "new.txt" };

        _mockFileSystem.FileRename(Arg.Any<string>(), Arg.Any<FileName>())
            .Returns(new OperationResult.Success("File renamed"));

        OperationResult result = _handler.Handle(cmd, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1)
            .FileRename(
                "old.txt",
                Arg.Is<FileName>(fn => fn.Value == "new.txt"));
    }

    [Fact]
    public void Handle_FileRenameWithExtensionChange_ShouldWork()
    {
        string command = "file";
        string[] args = { "rename", "document.txt", "document.md" };

        _mockFileSystem.FileRename(Arg.Any<string>(), Arg.Any<FileName>())
            .Returns(new OperationResult.Success("File renamed"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1)
            .FileRename(
                "document.txt",
                Arg.Is<FileName>(fn => fn.Value == "document.md"));
    }

    [Fact]
    public void Handle_FileRenameWithSameName_ShouldStillCallFileSystem()
    {
        string command = "file";
        string[] args = { "rename", "file.txt", "file.txt" };

        _mockFileSystem.FileRename(Arg.Any<string>(), Arg.Any<FileName>())
            .Returns(new OperationResult.Success("File renamed"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1)
            .FileRename(
                "file.txt",
                Arg.Is<FileName>(fn => fn.Value == "file.txt"));
    }

    [Fact]
    public void Handle_FileWithWrongSubcommand_ShouldCallNext()
    {
        string command = "file";
        string[] args = { "move", "file.txt", "newfile.txt" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }
}