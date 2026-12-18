using Itmo.ObjectOrientedProgramming.Lab2.Extensions;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Notifications;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients.Adapters;

public class NotificationRecipientAdapter : IRecipient
{
    private readonly INotification _notification;

    private readonly ISuspiciousWordChecker _suspiciousWordChecker;

    public NotificationRecipientAdapter(INotification notification, ISuspiciousWordChecker suspiciousWordChecker)
    {
        _notification = notification;
        _suspiciousWordChecker = suspiciousWordChecker;
    }

    public void ReceiveMessage(IMessage message)
    {
        if (_suspiciousWordChecker.TryDetectSuspiciousWord(message))
        {
            _notification.Notify($"Suspicious word detected in {message.Title}");
        }
        else
        {
            Console.WriteLine($"Message {message.Title} is safe");
        }
    }
}