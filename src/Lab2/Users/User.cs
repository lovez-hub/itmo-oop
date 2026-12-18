using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Results;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab2.Users;

public class User : IUser
{
    private readonly Dictionary<IMessage, AddMessageStatus> _messages = new Dictionary<IMessage, AddMessageStatus>();

    public string Name { get; }

    public User(string name)
    {
        Name = name;
    }

    public AddMessageStatus MarkMessage(IMessage message)
    {
        if (!_messages.TryGetValue(message, out AddMessageStatus? status))
        {
            return new AddMessageStatus.NotFound(message.Title);
        }

        return status switch
        {
            AddMessageStatus.Unreaded => MarkMessageReaded(message),
            AddMessageStatus.Readed => new AddMessageStatus.AlreadyReaded(message.Title),
            _ => throw new UnreachableException(),
        };
    }

    public void RecieveMessage(IMessage message)
    {
        _messages.TryAdd(message, new AddMessageStatus.Unreaded(message.Title));
    }

    public AddMessageStatus ReturnStatus(IMessage message)
    {
        return _messages[message];
    }

    public int GetUnreadMessagesCount()
    {
        return _messages.Count(message => message.Value is AddMessageStatus.Unreaded);
    }

    private AddMessageStatus.Readed MarkMessageReaded(IMessage message)
    {
        var readStatus = new AddMessageStatus.Readed(message.Title);
        _messages[message] = readStatus;
        return readStatus;
    }
}