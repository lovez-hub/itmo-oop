using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab2.Notifications;

public class TextNotification : INotification
{
    public void Notify()
    {
        throw new UnreachableException();
    }

    public void Notify(string message)
    {
        Console.WriteLine(message);
    }
}