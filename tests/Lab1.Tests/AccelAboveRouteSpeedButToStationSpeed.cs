using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Services;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class AccelAboveRouteSpeedButToStationSpeed
{
    [Fact]
    public void PassRoute()
    {
        var train = new Train(187.5, 5000, 1);
        var route = new Route(75);
        var routeServices = new RouteServices(route);
        routeServices.AddSegment(new PoweredMagneticSegment(100, 5000));
        routeServices.AddSegment(new Station(500, 80));
        routeServices.AddSegment(new BasicMagneticSegment(200));

        AddRouteResult result = routeServices.TryPassRoute(train);

        Assert.False(result is AddRouteResult.Success);
    }
}