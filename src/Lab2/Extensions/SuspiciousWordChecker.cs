using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public class SuspiciousWordChecker : ISuspiciousWordChecker
{
    private readonly List<string> _suspiciousWords = new List<string>();

    public void AddSuspiciousWord(IEnumerable<string> words)
    {
        _suspiciousWords.AddRange(words);
    }

    public bool TryDetectSuspiciousWord(IMessage message)
    {
        foreach (string word in _suspiciousWords)
        {
            if (message.Body.Contains(word, StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}