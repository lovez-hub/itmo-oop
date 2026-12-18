using System.ComponentModel.DataAnnotations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Presentation.Models.Sessions;

public record CreateUserSessionModel(
    Guid AccountId,
    [Required, RegularExpression("[0-9]{4}")] string PinCode);
