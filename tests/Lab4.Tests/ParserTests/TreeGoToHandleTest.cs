using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.TreeCommandsHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class TreeGoToHandleTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly TreeGoToCommandHandler _handler;

    public TreeGoToHandleTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _handler = new TreeGoToCommandHandler(_mockFileSystem);
    }

    [Fact]
    public void Handle_TreeGoToWithPath_ShouldCallFileSystemTreeGoTo()
    {
        string command = "tree";
        string[] args = { "goto", "/home/user/documents" };

        _mockFileSystem.TreeGoTo(Arg.Any<string>())
            .Returns(new OperationResult.Success("Navigated"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).TreeGoTo("/home/user/documents");
    }

    [Fact]
    public void Handle_TreeGoToWithRelativePath_ShouldPassRelativePath()
    {
        string command = "tree";
        string[] args = { "goto", "../parent" };

        _mockFileSystem.TreeGoTo(Arg.Any<string>())
            .Returns(new OperationResult.Success("Navigated"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1).TreeGoTo("../parent");
    }

    [Fact]
    public void Handle_TreeGoToWithDotPath_ShouldPassDotPath()
    {
        string command = "tree";
        string[] args = { "goto", "." };

        _mockFileSystem.TreeGoTo(Arg.Any<string>())
            .Returns(new OperationResult.Success("Navigated"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1).TreeGoTo(".");
    }

    [Fact]
    public void Handle_TreeWithWrongSubcommand_ShouldCallNext()
    {
        string command = "tree";
        string[] args = { "list", "-d", "2" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }

    [Theory]
    [InlineData("TREE", "GOTO")]
    [InlineData("Tree", "GoTo")]
    [InlineData("tree", "GOTO")]
    public void Handle_TreeGoToCaseInsensitive_ShouldWork(string cmd, string subCmd)
    {
        string[] args = { subCmd, "/test/path" };

        _mockFileSystem.TreeGoTo(Arg.Any<string>())
            .Returns(new OperationResult.Success("Navigated"));

        OperationResult result = _handler.Handle(cmd, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).TreeGoTo("/test/path");
    }
}