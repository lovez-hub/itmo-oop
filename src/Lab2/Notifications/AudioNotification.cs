using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab2.Notifications;

public class AudioNotification : INotification
{
    public void Notify()
    {
        Console.Beep();
    }

    public void Notify(string message)
    {
        throw new UnreachableException();
    }
}