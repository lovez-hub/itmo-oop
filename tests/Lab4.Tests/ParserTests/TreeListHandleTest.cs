using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.TreeCommandsHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class TreeListHandleTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly TreeListCommandHandler _handler;

    public TreeListHandleTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _handler = new TreeListCommandHandler(_mockFileSystem);
    }

    [Fact]
    public void Handle_TreeListWithDepthFlag_ShouldParseDepthCorrectly()
    {
        string command = "tree";
        string[] args = { "list", "-d", "3" };

        _mockFileSystem.TreeList(Arg.Any<Depth>())
            .Returns(new OperationResult.TreeDisplay("tree output"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.TreeDisplay>(result);
        _mockFileSystem.Received(1).TreeList(Arg.Is<Depth>(d => d.Value == 3));
    }

    [Fact]
    public void Handle_TreeListWithoutDepthFlag_ShouldUseDefaultDepth()
    {
        string command = "tree";
        string[] args = { "list" };

        _mockFileSystem.TreeList(Arg.Any<Depth>())
            .Returns(new OperationResult.TreeDisplay("tree output"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.TreeDisplay>(result);
        _mockFileSystem.Received(1).TreeList(Arg.Is<Depth>(d => d.Value == 1));
    }

    [Theory]
    [InlineData("1")]
    [InlineData("5")]
    [InlineData("10")]
    [InlineData("100")]
    public void Handle_TreeListWithVariousDepths_ShouldParseCorrectly(string depthStr)
    {
        string command = "tree";
        string[] args = { "list", "-d", depthStr };
        int expectedDepth = int.Parse(depthStr);

        _mockFileSystem.TreeList(Arg.Any<Depth>())
            .Returns(new OperationResult.TreeDisplay("tree output"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.TreeDisplay>(result);
        _mockFileSystem.Received(1).TreeList(Arg.Is<Depth>(d => d.Value == expectedDepth));
    }

    [Fact]
    public void Handle_NonTreeCommand_ShouldCallNext()
    {
        string command = "file";
        string[] args = { "list" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }

    [Theory]
    [InlineData("TREE", "LIST")]
    [InlineData("Tree", "List")]
    [InlineData("tree", "LIST")]
    public void Handle_TreeListCaseInsensitive_ShouldWork(string cmd, string subCmd)
    {
        string[] args = { subCmd, "-d", "2" };

        _mockFileSystem.TreeList(Arg.Any<Depth>())
            .Returns(new OperationResult.TreeDisplay("tree output"));

        OperationResult result = _handler.Handle(cmd, args);

        Assert.IsType<OperationResult.TreeDisplay>(result);
        _mockFileSystem.Received(1).TreeList(Arg.Is<Depth>(d => d.Value == 2));
    }

    [Theory]
    [InlineData("-D")]
    [InlineData("-d")]
    public void Handle_DepthFlagCaseInsensitive_ShouldWork(string flag)
    {
        string command = "tree";
        string[] args = { "list", flag, "5" };

        _mockFileSystem.TreeList(Arg.Any<Depth>())
            .Returns(new OperationResult.TreeDisplay("tree output"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.TreeDisplay>(result);
        _mockFileSystem.Received(1).TreeList(Arg.Is<Depth>(d => d.Value == 5));
    }
}