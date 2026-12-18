using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Routes;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Route
{
    private readonly List<RouteSegment> _segments = new List<RouteSegment>();

    private double MaxAllowedSpeed { get; }

    public Route(double maxAllowedSpeed)
    {
        MaxAllowedSpeed = maxAllowedSpeed;
    }

    public void AddSegment(RouteSegment segment)
    {
        _segments.Add(segment);
    }

    public AddRouteResult TryPassRoute(Train train)
    {
        foreach (RouteSegment segment in _segments)
        {
            AddSegmentResult result = segment.TryPassSegment(train);

            if (result is AddSegmentResult.Failure)
                return new AddRouteResult.Failure();
        }

        if (train.Speed > MaxAllowedSpeed)
            return new AddRouteResult.Failure();
        return new AddRouteResult.Success();
    }
}