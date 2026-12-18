using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public interface ISuspiciousWordChecker
{
    bool TryDetectSuspiciousWord(IMessage message);
}