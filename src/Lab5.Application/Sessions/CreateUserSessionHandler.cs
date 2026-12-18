using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using Mediator;
using static Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.CreateUserSession;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;

internal class CreateUserSessionHandler : IRequestHandler<Command, Response>
{
    private readonly ISessionRepository _sessionRepository;

    private readonly IAccountRepository _accountRepository;

    public CreateUserSessionHandler(ISessionRepository sessionRepository, IAccountRepository accountRepository)
    {
        _sessionRepository = sessionRepository;
        _accountRepository = accountRepository;
    }

    public async ValueTask<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        if (request.AccountId == Guid.Empty)
            return new Response(new AuthenticationResultDto.AccountNotFound("Account not found"));

        Account? account =
            await _accountRepository.FindByIdAsync(new AccountId(request.AccountId), cancellationToken);
        if (account is null)
        {
            return new Response(new AuthenticationResultDto.AccountNotFound("Account not found"));
        }

        var pinCode = new PinCode(request.PinCode);
        if (!account.VerifyPinCode(pinCode))
        {
            return new Response(new AuthenticationResultDto.InvalidPinCode("PinCode is not valid"));
        }

        var sessionId = SessionId.New();
        var session = new UserSession(account.Id, sessionId);

        await _sessionRepository.SaveAsync(session, cancellationToken);
        return new Response(new AuthenticationResultDto.Success(sessionId.Value));
    }
}