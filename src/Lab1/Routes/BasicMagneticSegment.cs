using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public class BasicMagneticSegment : RouteSegment
{
    private double _distance;

    public override double Distance { get => _distance; protected set => _distance = value; }

    public BasicMagneticSegment(double distance)
    {
        _distance = distance;
    }

    public override AddSegmentResult TryPassSegment(Entities.Train train)
    {
        train.ResetAcceleration();
        train.ResetForce();
        train.CalculateTime(Distance);
        if (train.Time == -1)
            return new AddSegmentResult.Failure();
        return new AddSegmentResult.Success();
    }
}