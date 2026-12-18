using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Services;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Transactions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using NSubstitute;
using Xunit;
using static Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions.WithdrawalOperation;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.Transactions;

public class WithdrawalOperationTest
{
    private readonly IAccountRepository _accountRepository;
    private readonly ISessionContext _context;
    private readonly WithdrawalOperationHandler _handler;

    public WithdrawalOperationTest()
    {
        _accountRepository = Substitute.For<IAccountRepository>();
        _context = Substitute.For<ISessionContext>();
        _handler = new WithdrawalOperationHandler(_accountRepository, _context);
    }

    [Fact]
    public async Task Handle_WhenSufficientBalance()
    {
        var sessionId = SessionId.New();
        var accountId = AccountId.New();
        var initialBalance = new Money(1000m);
        decimal withdrawalAmount = 300m;
        decimal expectedBalance = 700m;

        var session = new UserSession(accountId, sessionId);
        var account = new Account(
            accountId,
            new AccountNumber("1234567890"),
            initialBalance,
            new PinCode("1234"));

        _context
            .FindAccountAsync(
                Arg.Is<Guid>(id => id == sessionId.Value),
                Arg.Any<CancellationToken>())
            .Returns(new SessionContextResult.Success(session, account));

        var command = new Command(sessionId.Value, withdrawalAmount);

        Response response = await _handler.Handle(command, CancellationToken.None);

        Assert.IsType<WithdrawalResultDto.Success>(response.Result);

        var successResult = (WithdrawalResultDto.Success)response.Result;
        Assert.Equal(expectedBalance, successResult.NewBalance);

        await _accountRepository
            .Received(1)
            .SaveAsync(
                Arg.Is<Account>(a => a.Balance.Value == expectedBalance),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenInsufficientBalance()
    {
        var sessionId = SessionId.New();
        var accountId = AccountId.New();
        var initialBalance = new Money(100m);
        decimal withdrawalAmount = 500m;

        var session = new UserSession(accountId, sessionId);
        var account = new Account(
            accountId,
            new AccountNumber("1234567890"),
            initialBalance,
            new PinCode("1234"));

        _context
            .FindAccountAsync(
                Arg.Is<Guid>(id => id == sessionId.Value),
                Arg.Any<CancellationToken>())
            .Returns(new SessionContextResult.Success(session, account));

        var command = new Command(sessionId.Value, withdrawalAmount);

        Response response = await _handler.Handle(command, CancellationToken.None);

        Assert.IsType<WithdrawalResultDto.InsufficientBalance>(response.Result);

        await _accountRepository
            .DidNotReceive()
            .SaveAsync(Arg.Any<Account>(), Arg.Any<CancellationToken>());
    }
}