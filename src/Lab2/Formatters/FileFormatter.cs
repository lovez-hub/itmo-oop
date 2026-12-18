using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class FileFormatter : IFormatter
{
    private readonly string _filePath;
    private readonly IMarkdownConvert _markdownConvert;

    public FileFormatter(string filePath, IMarkdownConvert markdownConvert)
    {
        _filePath = filePath;
        _markdownConvert = markdownConvert;
    }

    public void Format(IMessage message)
    {
        File.WriteAllText(_filePath, _markdownConvert.Convert(message));
    }
}