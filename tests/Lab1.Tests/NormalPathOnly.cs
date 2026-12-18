using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Routes;
using Itmo.ObjectOrientedProgramming.Lab1.Services;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class NormalPathOnly
{
    [Fact]
    public void PassRoute()
    {
        var train = new Train(100, 5000, 1);
        var route = new Route(100);
        var routeServices = new RouteServices(route);
        routeServices.AddSegment(new BasicMagneticSegment(1000));

        AddRouteResult result = routeServices.TryPassRoute(train);

        Assert.False(result is AddRouteResult.Success);
    }
}