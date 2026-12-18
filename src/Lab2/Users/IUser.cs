using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Results;

namespace Itmo.ObjectOrientedProgramming.Lab2.Users;

public interface IUser
{
    string Name { get; }

    AddMessageStatus MarkMessage(IMessage message);

    void RecieveMessage(IMessage message);
}