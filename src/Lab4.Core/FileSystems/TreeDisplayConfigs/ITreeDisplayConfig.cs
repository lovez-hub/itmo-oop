namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.TreeDisplayConfigs;

public interface ITreeDisplayConfig
{
    string FolderSymbol { get; }

    string FileSymbol { get; }

    string IndentSymbol { get; }

    string LastIndentSymbol { get; }

    string ItemPrefix { get; }

    string LastItemPrefix { get; }
}