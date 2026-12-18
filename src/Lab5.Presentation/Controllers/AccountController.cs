using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Presentation.Models.Accounts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IMediator _mediator;

    public CancellationToken CancellationToken => HttpContext.RequestAborted;

    public AccountController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<CreateAccountResultDto>> CreateAccount(
        [FromBody] CreateAccountModel model)
    {
        var command = new CreateAccount.Command(
            model.SessionId,
            model.AccountNumber,
            model.Amount,
            model.PinCode);
        CreateAccount.Response response = await _mediator.Send(command, CancellationToken);
        return response.Result switch
        {
            CreateAccountResultDto.Success success => Ok(new
            {
                accountId = success.Account.Id.Value,
                accountNumber = success.Account.Number.Value,
                balance = success.Account.Balance.Value,
                message = "Account created successfully",
                createdAt = DateTime.Now,
            }),
            CreateAccountResultDto.AccountAlreadyExists => BadRequest("Account already exists"),
            CreateAccountResultDto.UnauthorizedAccess => Unauthorized("Access denied"),
            CreateAccountResultDto.SessionNotFound => BadRequest("Session not found"),
            _ => BadRequest("Unknown Error"),
        };
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] CreateDepositModel model)
    {
        var command = new DepositOperation.Command(model.SessionId, model.Amount);
        DepositOperation.Response response = await _mediator.Send(command, CancellationToken);

        return response.Result switch
        {
            DepositResultDto.Success success => Ok(new
            {
                Balance = success.NewBalance,
                message = "Deposited successfully",
            }),
            DepositResultDto.Failure failure => BadRequest(failure.Message),
            _ => BadRequest("Unknown Error"),
        };
    }

    [HttpPost("withdrawal")]
    public async Task<IActionResult> Withdrawal([FromBody] CreateWithdrawalModel model)
    {
        var command = new WithdrawalOperation.Command(model.SessionId, model.Amount);
        WithdrawalOperation.Response response = await _mediator.Send(command, CancellationToken);

        return response.Result switch
        {
            WithdrawalResultDto.Success success => Ok(new
            {
                Balance = success.NewBalance,
                message = "Withdrawn successfully",
            }),
            WithdrawalResultDto.Failure failure => BadRequest(failure.Message),
            WithdrawalResultDto.InsufficientBalance insufficientBalance => BadRequest(insufficientBalance.Message),
            _ => BadRequest("Unknown Error"),
        };
    }

    [HttpGet("{sessionId}/history")]
    public async Task<IActionResult> GetHistoryTransactions([FromRoute] Guid sessionId)
    {
        var query = new GetHistoryOperation.Query(sessionId);
        GetHistoryOperation.Response response = await _mediator.Send(query, CancellationToken);

        return response.Result switch
        {
            GetHistoryResultDto.Success success => Ok(success.Transactions),
            GetHistoryResultDto.Failure failure => BadRequest(failure.Message),
            _ => BadRequest("Unknown Error"),
        };
    }

    [HttpGet("{sessionId}/balance")]
    public async Task<IActionResult> GetBalance([FromRoute] Guid sessionId)
    {
        var query = new GetBalanceOperation.Query(sessionId);
        GetBalanceOperation.Response response = await _mediator.Send(query, CancellationToken);

        return response.Result switch
        {
            GetBalanceResultDto.Success success => Ok(new
            {
                Balance = success.Amount,
            }),
            GetBalanceResultDto.AccountNotFound accountNotFound => BadRequest(accountNotFound.Message),
            GetBalanceResultDto.SessionNotFound sessionNotFound => BadRequest(sessionNotFound.Message),
            GetBalanceResultDto.UnauthorizedAccess access => Unauthorized(access.Message),
            _ => BadRequest("Unknown Error"),
        };
    }
}