using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public class PoweredMagneticSegment : RouteSegment
{
    private double Force { get; set; }

    private double _distance;

    public override double Distance { get => _distance; protected set => _distance = value; }

    public PoweredMagneticSegment(double distance, double force)
    {
        _distance = distance;
        Force = force;
    }

    public override AddSegmentResult TryPassSegment(Entities.Train train)
    {
        if (!train.TryApplyForce(Force))
            return new AddSegmentResult.Failure();

        train.CalculateTime(Distance);
        if (train.Time == -1)
            return new AddSegmentResult.Failure();
        return new AddSegmentResult.Success();
    }
}