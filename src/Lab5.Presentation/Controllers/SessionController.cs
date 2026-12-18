using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Presentation.Models.Sessions;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionController : ControllerBase
{
    private readonly IMediator _mediator;

    public CancellationToken CancellationToken => HttpContext.RequestAborted;

    public SessionController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("user")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserSessionModel model)
    {
        var command = new CreateUserSession.Command(model.AccountId, model.PinCode);
        CreateUserSession.Response response = await _mediator.Send(command, CancellationToken);

        return response.Result switch
        {
            AuthenticationResultDto.Success success => Ok(new
            {
                sessionId = success.Id,
                message = "User created successfully",
            }),
            AuthenticationResultDto.AccountNotFound accountNotFound => BadRequest(accountNotFound.Message),
            AuthenticationResultDto.InvalidPinCode invalidPinCode => Unauthorized(invalidPinCode.Message),
            _ => BadRequest("Unknown Error"),
        };
    }

    [HttpPost("admin")]
    public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminSessionModel model)
    {
        var command = new CreateAdminSession.Command(model.Password);
        CreateAdminSession.Response response = await _mediator.Send(command, CancellationToken);

        return response.Result switch
        {
            AuthenticationResultDto.Success success => Ok(new
            {
                sessionId = success.Id,
                message = "Admin logged successfully",
            }),
            AuthenticationResultDto.InvalidSystemPassword invalidSystemPassword => Unauthorized(invalidSystemPassword
                .Message),
            _ => BadRequest("Unknown Error"),
        };
    }
}