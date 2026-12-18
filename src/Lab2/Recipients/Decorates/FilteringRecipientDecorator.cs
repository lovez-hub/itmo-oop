using Itmo.ObjectOrientedProgramming.Lab2.Filters;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients.Decorates;

public class FilteringRecipientDecorator : IRecipient
{
    private readonly IFilter _filter;
    private readonly IRecipient _recipient;

    public FilteringRecipientDecorator(IRecipient recipient, IFilter filter)
    {
        _recipient = recipient;
        _filter = filter;
    }

    public void ReceiveMessage(IMessage message)
    {
        if (_filter.ApplyFilter(message))
        {
            _recipient.ReceiveMessage(message);
        }
    }
}