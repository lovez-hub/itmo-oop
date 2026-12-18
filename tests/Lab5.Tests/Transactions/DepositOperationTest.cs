using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Services;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Transactions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using NSubstitute;
using Xunit;
using static Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions.DepositOperation;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.Transactions;

public class DepositOperationTest
{
    private readonly IAccountRepository _accountRepository;
    private readonly ISessionContext _context;
    private readonly DepositOperationHandler _handler;

    public DepositOperationTest()
    {
        _accountRepository = Substitute.For<IAccountRepository>();
        _context = Substitute.For<ISessionContext>();
        _handler = new DepositOperationHandler(_context, _accountRepository);
    }

    [Fact]
    public async Task Handle_WhenValidDeposit()
    {
        var sessionId = SessionId.New();
        var accountId = AccountId.New();
        var initialBalance = new Money(500m);
        decimal depositAmount = 200m;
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
        var command = new Command(sessionId.Value, depositAmount);

        Response response = await _handler.Handle(command, CancellationToken.None);

        Assert.IsType<DepositResultDto.Success>(response.Result);

        var successResult = (DepositResultDto.Success)response.Result;
        Assert.Equal(expectedBalance, successResult.NewBalance);

        await _accountRepository
            .Received(1)
            .SaveAsync(
                Arg.Is<Account>(a => a.Balance.Value == expectedBalance),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenDepositToZeroBalance()
    {
        var sessionId = SessionId.New();
        var accountId = AccountId.New();
        var initialBalance = new Money(0m);
        decimal depositAmount = 1000m;
        decimal expectedBalance = 1000m;

        var session = new UserSession(accountId, sessionId);
        var account = new Account(
            accountId,
            new AccountNumber("9876543210"),
            initialBalance,
            new PinCode("5678"));

        _context
            .FindAccountAsync(
                Arg.Is<Guid>(id => id == sessionId.Value),
                Arg.Any<CancellationToken>())
            .Returns(new SessionContextResult.Success(session, account));
        var command = new Command(sessionId.Value, depositAmount);

        Response response = await _handler.Handle(command, CancellationToken.None);

        Assert.IsType<DepositResultDto.Success>(response.Result);

        var successResult = (DepositResultDto.Success)response.Result;
        Assert.Equal(expectedBalance, successResult.NewBalance);

        await _accountRepository
            .Received(1)
            .SaveAsync(
                Arg.Is<Account>(a => a.Balance.Value == expectedBalance),
                Arg.Any<CancellationToken>());
    }
}