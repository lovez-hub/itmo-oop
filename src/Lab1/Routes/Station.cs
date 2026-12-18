using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Routes;

public class Station : RouteSegment
{
    private double _distance;

    public override double Distance { get => _distance; protected set => _distance = value; }

    private double AllowedSpeed { get; }

    public Station(double distance, double allowedSpeed)
    {
        AllowedSpeed = allowedSpeed;
        _distance = distance;
    }

    public override AddSegmentResult TryPassSegment(Entities.Train train)
    {
        train.ResetAcceleration();
        train.ResetForce();
        train.CalculateTime(Distance);
        if (train.Time == -1 || train.Speed > AllowedSpeed)
        {
            return new AddSegmentResult.Failure();
        }

        return new AddSegmentResult.Success();
    }
}