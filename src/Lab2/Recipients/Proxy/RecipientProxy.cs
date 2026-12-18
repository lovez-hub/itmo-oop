using Itmo.ObjectOrientedProgramming.Lab2.Filters;
using Itmo.ObjectOrientedProgramming.Lab2.Loggers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients.Proxy;

public class RecipientProxy : IRecipient
{
    private readonly IFilter _filter;

    private readonly ILogger? _logger;
    private readonly IRecipient _recipient;

    public RecipientProxy(IRecipient recipient, ILogger? logger, IFilter filter)
    {
        _recipient = recipient;
        _logger = logger;
        _filter = filter;
    }

    public void ReceiveMessage(IMessage message)
    {
        if (_filter.ApplyFilter(message))
        {
            Log(message);
            _recipient.ReceiveMessage(message);
        }
    }

    public void Log(IMessage message)
    {
        if (_logger != null)
        {
            string logEntry = $"{message.Title} -- {message.Body} Priority: {message.Priority}";
            _logger.Log(logEntry);
        }
    }
}