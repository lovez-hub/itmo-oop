using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Mediator;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;

public static class CreateAccount
{
    public sealed record Command(Guid SessionId, string AccountNumber, decimal Balance, string PinCode)
        : IRequest<Response>;

    public sealed record Response(CreateAccountResultDto Result);
}