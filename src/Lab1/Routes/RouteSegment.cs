using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public abstract class RouteSegment
{
    public abstract double Distance { get; protected set; }

    public abstract AddSegmentResult TryPassSegment(Entities.Train train);
}