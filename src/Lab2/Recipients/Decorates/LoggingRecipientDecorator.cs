using Itmo.ObjectOrientedProgramming.Lab2.Loggers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients.Decorates;

public class LoggingRecipientDecorator : IRecipient
{
    private readonly ILogger _logger;
    private readonly IRecipient _recipient;

    public LoggingRecipientDecorator(IRecipient recipient, ILogger logger)
    {
        _recipient = recipient;
        _logger = logger;
    }

    public void ReceiveMessage(IMessage message)
    {
        _logger.Log($"Receiving {message.Title} -- {message.Body} Priority: {message.Priority}");
        _recipient.ReceiveMessage(message);
    }
}