using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Results;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Mapping;

public static class WithdrawalResultMapping
{
    public static WithdrawalResultDto AsDto(this WithdrawalResult result)
    {
        return result switch
        {
            WithdrawalResult.Success success => new WithdrawalResultDto.Success(success.NewBalance.Value),
            WithdrawalResult.InsufficientBalance insufficientBalance => new WithdrawalResultDto.InsufficientBalance(
                insufficientBalance.Message),
            WithdrawalResult.Failure failure => new WithdrawalResultDto.Failure(failure.Message),
            _ => throw new ArgumentOutOfRangeException(nameof(result), result, null),
        };
    }
}