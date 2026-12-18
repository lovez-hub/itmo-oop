using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Mediator;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;

public static class CreateAdminSession
{
    public sealed record Command(string SystemPassword) : IRequest<Response>;

    public sealed record Response(AuthenticationResultDto Result);
}