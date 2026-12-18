using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.Topics;

public class Topic : ITopic
{
    public string Title { get; }

    private readonly List<IRecipient> _recipients = new List<IRecipient>();

    public IReadOnlyCollection<IRecipient> Recipients => _recipients.AsReadOnly();

    public Topic(string title)
    {
        Title = title;
    }

    public void AddRecipient(IRecipient recipient)
    {
        _recipients.Add(recipient);
    }

    public void SendMessage(IMessage message)
    {
        foreach (IRecipient recipient in _recipients)
        {
            recipient.ReceiveMessage(message);
        }
    }
}