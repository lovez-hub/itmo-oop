using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using Mediator;
using static Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.CreateAccount;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Accounts;

internal class CreateAccountHandler : IRequestHandler<Command, Response>
{
    private readonly ISessionRepository _sessionRepository;

    private readonly IAccountRepository _accountRepository;

    public CreateAccountHandler(ISessionRepository sessionRepository, IAccountRepository accountRepository)
    {
        _sessionRepository = sessionRepository;
        _accountRepository = accountRepository;
    }

    public async ValueTask<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        ISession? session = await _sessionRepository.FindByIdAsync(new SessionId(request.SessionId), cancellationToken);
        if (session is null)
        {
            return new Response(new CreateAccountResultDto.SessionNotFound());
        }

        if (session is not AdminSession)
        {
            return new Response(new CreateAccountResultDto.UnauthorizedAccess());
        }

        var accountNumber = new AccountNumber(request.AccountNumber);
        Account? existAccount = await _accountRepository.FindByNumberAsync(accountNumber, cancellationToken);
        if (existAccount is not null)
        {
            return new Response(new CreateAccountResultDto.AccountAlreadyExists());
        }

        var accountId = AccountId.New();
        var pinCode = new PinCode(request.PinCode);
        var balance = new Money(request.Balance);

        var account = new Account(accountId, accountNumber, balance, pinCode);

        await _accountRepository.SaveAsync(account, cancellationToken);

        return new Response(new CreateAccountResultDto.Success(account));
    }
}