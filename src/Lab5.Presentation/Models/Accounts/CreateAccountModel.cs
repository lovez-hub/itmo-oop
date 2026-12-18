namespace Itmo.ObjectOrientedProgramming.Lab5.Presentation.Models.Accounts;

public record CreateAccountModel(Guid SessionId, string AccountNumber, decimal Amount, string PinCode);