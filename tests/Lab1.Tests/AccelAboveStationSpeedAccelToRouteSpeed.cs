using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Services;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class AccelAboveStationSpeedAccelToRouteSpeed
{
    [Fact]
    public void PassRoute()
    {
        var train = new Train(187.5, 8000, 1);
        var route = new Route(90);
        var routeServices = new RouteServices(route);
        routeServices.AddSegment(new PoweredMagneticSegment(100, 6000));
        routeServices.AddSegment(new BasicMagneticSegment(200));
        routeServices.AddSegment(new PoweredMagneticSegment(100, -1500));
        routeServices.AddSegment(new Station(600, 80));
        routeServices.AddSegment(new BasicMagneticSegment(200));
        routeServices.AddSegment(new PoweredMagneticSegment(100, 3750));
        routeServices.AddSegment(new BasicMagneticSegment(200));
        routeServices.AddSegment(new PoweredMagneticSegment(100, -935));
        AddRouteResult result = routeServices.TryPassRoute(train);

        Console.WriteLine("sadasdasdasd" + train.Time);

        Assert.True(result is AddRouteResult.Success);
    }
}