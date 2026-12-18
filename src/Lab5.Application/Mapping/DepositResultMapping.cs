using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Results;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Mapping;

public static class DepositResultMapping
{
    public static DepositResultDto AsDto(this DepositResult result)
    {
        return result switch
        {
            DepositResult.Success success => new DepositResultDto.Success(success.NewBalance.Value),
            DepositResult.Failure failure => new DepositResultDto.Failure(failure.Message),
            _ => throw new ArgumentOutOfRangeException(nameof(result), result, null),
        };
    }
}