using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using Mediator;
using static Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.CreateAdminSession;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;

internal class CreateAdminSessionHandler : IRequestHandler<Command, Response>
{
    private readonly ISessionRepository _sessionRepository;

    private readonly ISystemConfigRepository _configRepository;

    public CreateAdminSessionHandler(ISessionRepository sessionRepository, ISystemConfigRepository configRepository)
    {
        _sessionRepository = sessionRepository;
        _configRepository = configRepository;
    }

    public async ValueTask<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        bool isValid = await _configRepository.VerifySystemPasswordAsync(request.SystemPassword, cancellationToken);

        if (!isValid)
        {
            return new Response(new AuthenticationResultDto.InvalidSystemPassword("Password is incorrect"));
        }

        var sessionId = SessionId.New();
        var session = new AdminSession(sessionId);
        await _sessionRepository.SaveAsync(session, cancellationToken);

        return new Response(new AuthenticationResultDto.Success(sessionId.Value));
    }
}