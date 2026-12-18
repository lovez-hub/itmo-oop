using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Topics;

public interface ITopic
{
    string Title { get; }

    void SendMessage(IMessage message);
}