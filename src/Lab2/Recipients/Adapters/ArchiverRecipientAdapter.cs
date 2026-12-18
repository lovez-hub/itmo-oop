using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients.Adapters;

public class ArchiverRecipientAdapter : IRecipient
{
    private readonly IArchiver _archiver;

    public ArchiverRecipientAdapter(IArchiver archiver)
    {
        _archiver = archiver;
    }

    public void ReceiveMessage(IMessage message)
    {
        _archiver.Archive(message);
    }
}