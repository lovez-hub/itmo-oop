using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class MarkdownConvert : IMarkdownConvert
{
    public string Convert(IMessage message)
    {
        string convertedMessage = $"# {message.Title}\n\n{message.Body}";
        return convertedMessage;
    }
}