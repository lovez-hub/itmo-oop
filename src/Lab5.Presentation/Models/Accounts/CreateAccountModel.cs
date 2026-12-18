using System.ComponentModel.DataAnnotations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Presentation.Models.Accounts;

public record CreateAccountModel(
    Guid SessionId,
    [Required] string AccountNumber,
    [Range(typeof(decimal), "0", "79228162514264337593543950335")] decimal Amount,
    [Required, RegularExpression("[0-9]{4}")] string PinCode);
