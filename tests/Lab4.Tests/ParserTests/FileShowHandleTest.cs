using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class FileShowHandleTest
{
    private readonly IFileSystem _mockFileSystem;
    private readonly IModeFactory _mockModeFactory;
    private readonly IMode _mockMode;
    private readonly FileShowCommandHandler _handler;

    public FileShowHandleTest()
    {
        _mockFileSystem = Substitute.For<IFileSystem>();
        _mockModeFactory = Substitute.For<IModeFactory>();
        _mockMode = Substitute.For<IMode>();

        _mockModeFactory.CreateMode(Arg.Any<string>()).Returns(_mockMode);

        _handler = new FileShowCommandHandler(_mockFileSystem, _mockModeFactory);
    }

    [Fact]
    public void Handle_FileShowWithPath_ShouldCallFileSystemFileShow()
    {
        string command = "file";
        string[] args = { "show", "/path/to/file.txt" };

        _mockFileSystem.FileShow(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.FileContent("/path/to/file.txt", "content"));

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.FileContent>(result);
        _mockFileSystem.Received(1).FileShow("/path/to/file.txt", _mockMode);
    }

    [Fact]
    public void Handle_FileShowWithMode_ShouldUseSpecifiedMode()
    {
        string command = "file";
        string[] args = { "show", "file.txt", "-m", "console" };

        _mockFileSystem.FileShow(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.FileContent("file.txt", "content"));

        OperationResult result = _handler.Handle(command, args);

        _mockModeFactory.Received(1).CreateMode("console");
        _mockFileSystem.Received(1).FileShow("file.txt", _mockMode);
    }

    [Fact]
    public void Handle_FileShowWithoutMode_ShouldUseDefaultMode()
    {
        string command = "file";
        string[] args = { "show", "file.txt" };

        _mockFileSystem.FileShow(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.FileContent("file.txt", "content"));

        OperationResult result = _handler.Handle(command, args);

        _mockModeFactory.Received(1).CreateMode("local");
    }

    [Fact]
    public void Handle_FileShowWithRelativePath_ShouldPassRelativePath()
    {
        string command = "file";
        string[] args = { "show", "../config.json" };

        _mockFileSystem.FileShow(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.FileContent("../config.json", "{}"));

        OperationResult result = _handler.Handle(command, args);

        _mockFileSystem.Received(1).FileShow("../config.json", _mockMode);
    }

    [Fact]
    public void Handle_NonFileCommand_ShouldCallNext()
    {
        string command = "tree";
        string[] args = { "show", "file.txt" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }

    [Fact]
    public void Handle_FileWithWrongSubcommand_ShouldCallNext()
    {
        string command = "file";
        string[] args = { "delete", "file.txt" };

        OperationResult result = _handler.Handle(command, args);

        Assert.IsType<OperationResult.Failure>(result);
    }

    [Theory]
    [InlineData("FILE", "SHOW")]
    [InlineData("File", "Show")]
    [InlineData("file", "SHOW")]
    public void Handle_FileShowCaseInsensitive_ShouldWork(string cmd, string subCmd)
    {
        string[] args = { subCmd, "test.txt" };

        _mockFileSystem.FileShow(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.FileContent("test.txt", "content"));

        OperationResult result = _handler.Handle(cmd, args);

        Assert.IsType<OperationResult.FileContent>(result);
        _mockFileSystem.Received(1).FileShow("test.txt", _mockMode);
    }

    [Theory]
    [InlineData("-M")]
    [InlineData("-m")]
    public void Handle_ModeFlagCaseInsensitive_ShouldWork(string flag)
    {
        string command = "file";
        string[] args = { "show", "file.txt", flag, "custom" };

        _mockFileSystem.FileShow(Arg.Any<string>(), Arg.Any<IMode>())
            .Returns(new OperationResult.FileContent("file.txt", "content"));

        OperationResult result = _handler.Handle(command, args);

        _mockModeFactory.Received(1).CreateMode("custom");
    }
}