using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Services;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class AccelToRouteSpeed_Station
{
    [Fact]
    public void PassRoute()
    {
        var train = new Train(100, 6000, 1);
        var route = new Route(100);
        var routeServices = new RouteServices(route);
        routeServices.AddSegment(new PoweredMagneticSegment(100, 5000));
        routeServices.AddSegment(new BasicMagneticSegment(200));
        routeServices.AddSegment(new Station(500, 100));
        routeServices.AddSegment(new BasicMagneticSegment(500));

        AddRouteResult result = routeServices.TryPassRoute(train);

        Assert.True(result is AddRouteResult.Success);
    }
}