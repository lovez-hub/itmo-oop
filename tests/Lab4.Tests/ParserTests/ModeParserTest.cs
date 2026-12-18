using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.ModsParser;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.ParserTests;

public class ModeParserTest
{
    private readonly IModeFactory _mockFactory;
    private readonly IMode _mockMode;
    private readonly ModeParser _parser;

    public ModeParserTest()
    {
        _mockFactory = Substitute.For<IModeFactory>();
        _mockMode = Substitute.For<IMode>();
        _mockFactory.CreateMode(Arg.Any<string>()).Returns(_mockMode);
        _parser = new ModeParser(_mockFactory);
    }

    [Fact]
    public void ParseMode_WithModeFlagPresent_ShouldParseCorrectly()
    {
        string[] args = { "/path", "-m", "custom" };

        IMode result = _parser.ParseMode(args);

        Assert.Equal(_mockMode, result);
        _mockFactory.Received(1).CreateMode("custom");
    }

    [Fact]
    public void ParseMode_WithoutModeFlag_ShouldUseDefaultLocal()
    {
        string[] args = { "/path" };

        IMode result = _parser.ParseMode(args);

        _mockFactory.Received(1).CreateMode("local");
    }

    [Fact]
    public void ParseMode_WithEmptyArgs_ShouldUseDefaultLocal()
    {
        string[] args = Array.Empty<string>();

        IMode result = _parser.ParseMode(args);

        _mockFactory.Received(1).CreateMode("local");
    }

    [Theory]
    [InlineData("-m")]
    [InlineData("-M")]
    public void ParseMode_ModeFlagCaseInsensitive_ShouldWork(string flag)
    {
        string[] args = { "/path", flag, "console" };

        IMode result = _parser.ParseMode(args);

        _mockFactory.Received(1).CreateMode("console");
    }

    [Fact]
    public void ParseMode_ModeFlagInMiddle_ShouldFindIt()
    {
        string[] args = { "file", "show", "/path/file.txt", "-m", "binary" };

        IMode result = _parser.ParseMode(args);

        _mockFactory.Received(1).CreateMode("binary");
    }

    [Fact]
    public void ParseMode_ModeFlagAtEnd_ShouldNotCrash()
    {
        string[] args = { "/path", "-m" };

        IMode result = _parser.ParseMode(args);

        _mockFactory.Received(1).CreateMode("local");
    }

    [Fact]
    public void ParseMode_MultipleFlags_ShouldUseFirstMode()
    {
        string[] args = { "/path", "-m", "first", "-m", "second" };

        IMode result = _parser.ParseMode(args);

        _mockFactory.Received(1).CreateMode("first");
    }

    [Theory]
    [InlineData("local")]
    [InlineData("console")]
    [InlineData("custom-mode")]
    [InlineData("another_mode")]
    public void ParseMode_VariousModeValues_ShouldPassToFactory(string modeValue)
    {
        string[] args = { "/path", "-m", modeValue };

        IMode result = _parser.ParseMode(args);

        _mockFactory.Received(1).CreateMode(modeValue);
    }

    [Fact]
    public void ParseMode_ModeFlagWithOtherFlags_ShouldParseCorrectly()
    {
        string[] args = { "list", "-d", "3", "-m", "verbose" };

        IMode result = _parser.ParseMode(args);

        _mockFactory.Received(1).CreateMode("verbose");
    }
}