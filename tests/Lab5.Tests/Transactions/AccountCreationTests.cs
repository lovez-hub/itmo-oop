using Itmo.ObjectOrientedProgramming.Lab5.Application.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Sessions;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.Transactions;

public class AccountCreationTests
{
    [Fact]
    public async Task ConcurrentCreationAcceptsOneAccountPerNumber()
    {
        var accounts = new InMemoryAccountRepository();
        var sessions = new InMemorySessionRepository();
        var admin = new AdminSession(SessionId.New());
        await sessions.SaveAsync(admin);
        var handler = new CreateAccountHandler(sessions, accounts);
        var command = new CreateAccount.Command(admin.Id.Value, "number", 0, "1234");

        CreateAccount.Response[] responses = await Task.WhenAll(
            Enumerable.Range(0, 20).Select(_ => Task.Run(async () => await handler.Handle(command, CancellationToken.None))));

        Assert.Single(responses, response => response.Result is CreateAccountResultDto.Success);
        Assert.Equal(19, responses.Count(response => response.Result is CreateAccountResultDto.AccountAlreadyExists));
        Assert.Single(await accounts.GetAllAsync());
    }
}
