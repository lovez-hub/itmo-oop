using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class ConsoleFormatter : IFormatter
{
    private readonly IMarkdownConvert _markdownConvert;

    public ConsoleFormatter(IMarkdownConvert markdownConvert)
    {
        _markdownConvert = markdownConvert;
    }

    public void Format(IMessage message)
    {
        Console.WriteLine(_markdownConvert.Convert(message));
    }
}