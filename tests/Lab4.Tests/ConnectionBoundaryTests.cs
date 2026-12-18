using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods.ModsType;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.States;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public sealed class ConnectionBoundaryTests : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory();
    private readonly ConnectState _state;
    private readonly string _root;
    private readonly string _sibling;

    public ConnectionBoundaryTests()
    {
        _root = _temp.CreateSubdirectory("data").FullName;
        _sibling = _temp.CreateSubdirectory("data-copy").FullName;
        var root = new FilePath(_root);
        _state = new ConnectState(root, root);
        File.WriteAllText(Path.Join(_root, "entry.txt"), "inside");
        File.WriteAllText(Path.Join(_sibling, "entry.txt"), "outside");
    }

    [Fact]
    public void SiblingWithCommonPrefixIsOutside()
    {
        Assert.IsType<OperationResult.Failure>(_state.TreeGoTo("../data-copy"));
        Assert.IsType<OperationResult.Failure>(_state.FileShow("../data-copy/entry.txt", new LocalMode()));
        Assert.IsType<OperationResult.Failure>(_state.FileCopy("entry.txt", "../data-copy"));
        Assert.IsType<OperationResult.Failure>(_state.FileMove("../data-copy/entry.txt", "."));
        Assert.IsType<OperationResult.Failure>(_state.FileDelete("../data-copy/entry.txt"));
        Assert.Equal("outside", File.ReadAllText(Path.Join(_sibling, "entry.txt")));
    }

    [Fact]
    public void LinksCannotRedirectFileOperations()
    {
        if (OperatingSystem.IsWindows()) return;
        Directory.CreateSymbolicLink(Path.Join(_root, "linked"), _sibling);
        File.CreateSymbolicLink(Path.Join(_root, "alias"), Path.Join(_sibling, "entry.txt"));
        Assert.IsType<OperationResult.Failure>(_state.FileShow("linked/entry.txt", new LocalMode()));
        Assert.IsType<OperationResult.Failure>(_state.FileCopy("entry.txt", "alias"));
        Assert.IsType<OperationResult.Failure>(_state.FileRename("linked/entry.txt", new FileName("new")));
        Assert.DoesNotContain(
            new FileSystemEnumerator().EnumerateEntries(_root, new Depth(2)),
            entry => entry.Name == "linked");
        Assert.Equal("outside", File.ReadAllText(Path.Join(_sibling, "entry.txt")));
    }

    [Fact]
    public void NormalizedChildAndRootRemainUsable()
    {
        Directory.CreateDirectory(Path.Join(_root, "child"));
        Assert.IsType<OperationResult.Success>(_state.TreeGoTo("child"));
        Assert.IsType<OperationResult.Success>(_state.FileCopy("/entry.txt", "."));
        Assert.Equal("inside", File.ReadAllText(Path.Join(_root, "child", "entry.txt")));
        Assert.IsType<OperationResult.Success>(_state.TreeGoTo(".."));
    }

    public void Dispose()
    {
        _temp.Delete(recursive: true);
    }
}
