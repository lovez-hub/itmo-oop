using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.ConnectionCommandHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class ConnectHandleTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly IModeFactory _mockModeFactory;
    private readonly IMode _mockMode;
    private readonly ConnectCommandHandler _handler;

    public ConnectHandleTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _mockModeFactory = Substitute.For<IModeFactory>();
        _mockMode = Substitute.For<IMode>();

        _mockModeFactory.CreateMode(Arg.Any<string>()).Returns(_mockMode);

        _handler = new ConnectCommandHandler(_mockFileSystem, _mockModeFactory);
    }

    [Fact]
    public void Handle_ConnectWithPath_ShouldCallFileSystemConnect()
    {
        string command = "connect";
        string[] args = { "/home/user/documents" };

        _mockFileSystem.Connect(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.Success("Connected"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).Connect("/home/user/documents", _mockMode);
    }

    [Fact]
    public void Handle_ConnectWithPathAndMode_ShouldUseSpecifiedMode()
    {
        string command = "connect";
        string[] args = { "/home/user/documents", "-m", "local" };

        _mockFileSystem.Connect(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.Success("Connected"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockModeFactory.Received(1).CreateMode("local");
    }

    [Theory]
    [InlineData("CONNECT")]
    [InlineData("Connect")]
    [InlineData("CoNnEcT")]
    public void Handle_ConnectCommandCaseInsensitive_ShouldWork(string command)
    {
        string[] args = { "/test/path" };

        _mockFileSystem.Connect(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.Success("Connected"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).Connect("/test/path", _mockMode);
    }
}