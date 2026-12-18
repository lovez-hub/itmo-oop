using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Routes;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TrainStepTests
{
    [Fact]
    public void IncludesFinalStepAcrossSegments()
    {
        var train = new Train(20, 100, 0.5);
        var segment = new PoweredMagneticSegment(1, 80);
        Assert.IsType<AddSegmentResult.Success>(segment.TryPassSegment(train));
        Assert.Equal(0.5, train.Time);
        Assert.IsType<AddSegmentResult.Success>(new BasicMagneticSegment(2).TryPassSegment(train));
        Assert.Equal(1.5, train.Time);
    }

    [Fact]
    public void RejectedForceDoesNotMoveTrain()
    {
        var train = new Train(1, 2, 1);
        Assert.True(train.TryApplyForce(1));
        train.CalculateTime(1);
        double speed = train.Speed;
        double time = train.Time;
        Assert.False(train.TryApplyForce(-3));
        Assert.IsType<AddSegmentResult.Failure>(new PoweredMagneticSegment(2, 3).TryPassSegment(train));
        Assert.Equal(speed, train.Speed);
        Assert.Equal(time, train.Time);
    }

    [Fact]
    public void StationRejectsStoppedTrain()
    {
        var train = new Train(1, 2, 1);
        Assert.IsType<AddSegmentResult.Failure>(new Station(1, 100).TryPassSegment(train));
    }

    [Fact]
    public void SmallAccelerationStillAdvances()
    {
        var train = new Train(100, 5, 1);
        Assert.True(train.TryApplyForce(1));
        train.CalculateTime(0.01);
        Assert.Equal(0.01, train.Speed);
        Assert.Equal(1, train.Time);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(double.NaN, 1)]
    [InlineData(1, double.PositiveInfinity)]
    public void RejectsInvalidSimulationParameters(double weight, double step)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Train(weight, 5, step));
    }
}
