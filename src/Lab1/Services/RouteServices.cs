using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Routes;

namespace Itmo.ObjectOrientedProgramming.Lab1.Services;

public class RouteServices
{
    private readonly Route _route;

    public RouteServices(Route route)
    {
        _route = route;
    }

    public void AddSegment(RouteSegment segment)
    {
        _route.AddSegment(segment);
    }

    public AddRouteResult TryPassRoute(Train train)
    {
        return _route.TryPassRoute(train);
    }
}