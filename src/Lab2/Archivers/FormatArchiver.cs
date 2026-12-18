using Itmo.ObjectOrientedProgramming.Lab2.Formatters;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class FormatArchiver : IArchiver
{
    private readonly IFormatter _formatter;

    public FormatArchiver(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void Archive(IMessage message)
    {
        _formatter.Format(message);
    }

    public void ArchiveMessages(IReadOnlyCollection<IMessage> messages)
    {
        foreach (IMessage message in messages)
        {
            Archive(message);
        }
    }
}