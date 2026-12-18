namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.TreeDisplayConfigs;

public class DefaultDisplayConfig : ITreeDisplayConfig
{
    public string FolderSymbol { get; init; } = "📁";

    public string FileSymbol { get; init; } = "📄";

    public string IndentSymbol { get; init; } = "│   ";

    public string LastIndentSymbol { get; init; } = "    ";

    public string ItemPrefix { get; init; } = "|__";

    public string LastItemPrefix { get; init; } = "|--";
}