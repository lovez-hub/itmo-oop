using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Filters;

public class Filter : IFilter
{
    private readonly int _minPriorityThreshold;

    public Filter(int minPriorityThreshold)
    {
        _minPriorityThreshold = minPriorityThreshold;
    }

    public bool ApplyFilter(IMessage message)
    {
        return message.Priority >= _minPriorityThreshold;
    }
}