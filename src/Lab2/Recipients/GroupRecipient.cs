using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class GroupRecipient : IRecipient
{
    private readonly List<IRecipient> _members;

    public GroupRecipient(IReadOnlyCollection<IRecipient> members)
    {
        _members = new List<IRecipient>(members);
    }

    public void ReceiveMessage(IMessage message)
    {
        foreach (IRecipient recipient in _members)
        {
            recipient.ReceiveMessage(message);
        }
    }

    public void AddMember(IRecipient member)
    {
        _members.Add(member);
    }

    public void RemoveMember(IRecipient member)
    {
        _members.Remove(member);
    }
}