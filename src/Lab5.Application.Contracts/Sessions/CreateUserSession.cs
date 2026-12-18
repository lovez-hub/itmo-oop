using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Mediator;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;

public static class CreateUserSession
{
    public sealed record Command(Guid AccountId, string PinCode) : IRequest<Response>;

    public sealed record Response(AuthenticationResultDto Result);
}