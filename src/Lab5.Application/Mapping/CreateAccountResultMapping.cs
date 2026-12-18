using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Results;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Mapping;

public static class CreateAccountResultMapping
{
    public static CreateAccountResultDto AsDto(this CreateAccountResult result)
    {
        return result switch
        {
            CreateAccountResult.Success success => new CreateAccountResultDto.Success(success.Account),
            CreateAccountResult.SessionNotFound => new CreateAccountResultDto.SessionNotFound(),
            CreateAccountResult.AccountAlreadyExists => new CreateAccountResultDto.AccountAlreadyExists(),
            CreateAccountResult.UnauthorizedAccess => new CreateAccountResultDto.UnauthorizedAccess(),
            _ => throw new ArgumentOutOfRangeException(nameof(result), result, null),
        };
    }
}