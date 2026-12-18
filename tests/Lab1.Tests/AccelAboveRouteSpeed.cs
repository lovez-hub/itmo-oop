using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Services;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class AccelAboveRouteSpeed
{
    [Fact]
    public void PassRoute()
    {
        var train = new Train(500, 6000, 1);
        var route = new Route(80);
        var routeServices = new RouteServices(route);
        routeServices.AddSegment(new PoweredMagneticSegment(600, 6000));
        routeServices.AddSegment(new BasicMagneticSegment(500));

        AddRouteResult result = routeServices.TryPassRoute(train);
        Assert.False(result is AddRouteResult.Success);
    }
}