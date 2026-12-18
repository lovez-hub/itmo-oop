using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.ConnectionCommandHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class DisconnectHandleTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly DisconnectCommandHandler _handler;

    public DisconnectHandleTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _handler = new DisconnectCommandHandler(_mockFileSystem);
    }

    [Fact]
    public void Handle_DisconnectCommand_ShouldCallFileSystemDisconnect()
    {
        string command = "disconnect";
        string[] args = Array.Empty<string>();

        _mockFileSystem.Disconnect()
            .Returns(new OperationResult.Success("Disconnected"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).Disconnect();
    }

    [Theory]
    [InlineData("DISCONNECT")]
    [InlineData("Disconnect")]
    [InlineData("DiScOnNeCt")]
    public void Handle_DisconnectCommandCaseInsensitive_ShouldWork(string command)
    {
        string[] args = Array.Empty<string>();

        _mockFileSystem.Disconnect()
            .Returns(new OperationResult.Success("Disconnected"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).Disconnect();
    }

    [Fact]
    public void Handle_DisconnectWithArguments_ShouldStillWork()
    {
        string command = "disconnect";
        string[] args = { "extra", "arguments" };

        _mockFileSystem.Disconnect()
            .Returns(new OperationResult.Success("Disconnected"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Success>(result);
        _mockFileSystem.Received(1).Disconnect();
    }
}