using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class MemoryArchiver : IArchiver
{
    private readonly ICollection<IMessage> _memory;

    public MemoryArchiver(ICollection<IMessage> memory)
    {
        _memory = memory;
    }

    public void Archive(IMessage message)
    {
        _memory.Add(message);
    }

    public void ArchiveMessages(IReadOnlyCollection<IMessage> messages)
    {
        foreach (IMessage message in messages)
        {
            Archive(message);
        }
    }
}