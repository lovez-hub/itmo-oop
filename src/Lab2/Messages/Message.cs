namespace Itmo.ObjectOrientedProgramming.Lab2.Messages;

public class Message : IMessage
{
    public string Title { get; private set; }

    public string Body { get; private set; }

    public int Priority { get; private set; }

    public Message(string title, string body, int priority)
    {
        Title = title;
        Body = body;
        Priority = priority;
    }
}