using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Services;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class AccelAboveStationSpeed
{
    [Fact]
    public void PassRoute()
    {
        var train = new Train(187.5, 5000, 1);
        var route = new Route(100);
        var routeServices = new RouteServices(route);
        routeServices.AddSegment(new PoweredMagneticSegment(100, 5000));
        routeServices.AddSegment(new Station(500, 75));
        routeServices.AddSegment(new BasicMagneticSegment(200));

        AddRouteResult result = routeServices.TryPassRoute(train);

        Assert.False(result is AddRouteResult.Success);
    }
}