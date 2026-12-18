using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Mapping;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Services;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using Mediator;
using static Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions.DepositOperation;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Transactions;

internal class DepositOperationHandler : IRequestHandler<Command, Response>
{
    private readonly ISessionContext _context;

    private readonly IAccountRepository _accountRepository;

    public DepositOperationHandler(ISessionContext context, IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
        _context = context;
    }

    public async ValueTask<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        SessionContextResult context = await _context.FindAccountAsync(request.SessionId, cancellationToken);
        if (context is not SessionContextResult.Success success)
        {
            return context switch
            {
                SessionContextResult.SessionNotFound => new Response(new DepositResultDto.Failure("Session not found")),
                SessionContextResult.AccessDenied => new Response(new DepositResultDto.Failure("Access denied")),
                SessionContextResult.AccountNotFound => new Response(new DepositResultDto.Failure("Account not found")),
                _ => new Response(new DepositResultDto.Failure("Unknown error")),
            };
        }

        if (request.Amount <= 0)
            return new Response(new DepositResultDto.Failure("Amount must be positive"));

        cancellationToken.ThrowIfCancellationRequested();
        DepositResultDto result = success.Account.Deposit(new Money(request.Amount)).AsDto();
        if (result is DepositResultDto.Success)
        {
            await _accountRepository.SaveAsync(success.Account, CancellationToken.None);
        }

        return new Response(result);
    }
}