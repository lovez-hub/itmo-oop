using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Mapping;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Services;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using Mediator;
using static Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions.WithdrawalOperation;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Transactions;

internal class WithdrawalOperationHandler : IRequestHandler<Command, Response>
{
    private readonly ISessionContext _context;

    private readonly IAccountRepository _accountRepository;

    public WithdrawalOperationHandler(
        IAccountRepository accountRepository,
        ISessionContext context)
    {
        _accountRepository = accountRepository;
        _context = context;
    }

    public async ValueTask<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        SessionContextResult context = await _context.FindAccountAsync(request.Id, cancellationToken);
        if (context is not SessionContextResult.Success success)
        {
            return context switch
            {
                SessionContextResult.SessionNotFound => new Response(
                    new WithdrawalResultDto.Failure("Session not found")),
                SessionContextResult.AccessDenied => new Response(new WithdrawalResultDto.Failure("Access denied")),
                SessionContextResult.AccountNotFound => new Response(
                    new WithdrawalResultDto.Failure("Account not found")),
                _ => new Response(new WithdrawalResultDto.Failure("Unknown error")),
            };
        }

        if (request.Amount <= 0)
            return new Response(new WithdrawalResultDto.Failure("Amount must be positive"));

        cancellationToken.ThrowIfCancellationRequested();
        WithdrawalResultDto result = success.Account.Withdrawal(new Money(request.Amount)).AsDto();
        if (result is WithdrawalResultDto.Success)
        {
            await _accountRepository.SaveAsync(success.Account, CancellationToken.None);
        }

        return new Response(result);
    }
}