using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.TreeDisplayConfigs;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services.Renders;

public class TreeRender
{
    private readonly ITreeDisplayConfig _config;

    public TreeRender(ITreeDisplayConfig config)
    {
        _config = config;
    }

    public string Render(IEnumerable<FileSystemEntryBase> entries)
    {
        var builder = new StringBuilder();
        RenderRecursive(entries, builder, string.Empty);
        return builder.ToString();
    }

    private void RenderRecursive(
        IEnumerable<FileSystemEntryBase> entries,
        StringBuilder builder,
        string indent)
    {
        FileSystemEntryBase? previousEntry = null;

        foreach (FileSystemEntryBase entry in entries)
        {
            if (previousEntry is not null)
            {
                RenderEntry(previousEntry, builder, indent, isLastEntry: false);
            }

            previousEntry = entry;
        }

        if (previousEntry is not null)
        {
            RenderEntry(previousEntry, builder, indent, isLastEntry: true);
        }
    }

    private void RenderEntry(
        FileSystemEntryBase entry,
        StringBuilder builder,
        string indent,
        bool isLastEntry)
    {
        string line = isLastEntry ? _config.LastItemPrefix : _config.ItemPrefix;
        string symbol = entry is DirectoryEntry ? _config.FolderSymbol : _config.FileSymbol;

        builder.AppendLine($"{indent}{line}{symbol} {entry.Name}");

        if (entry is DirectoryEntry dir)
        {
            string newIndent = indent + (isLastEntry
                ? _config.LastIndentSymbol
                : _config.IndentSymbol);

            RenderRecursive(dir.GetChildren(), builder, newIndent);
        }
    }
}