using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public interface IArchiver
{
    void Archive(IMessage message);

    void ArchiveMessages(IReadOnlyCollection<IMessage> messages);
}