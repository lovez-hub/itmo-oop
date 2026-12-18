namespace Itmo.ObjectOrientedProgramming.Lab2.Notifications;

public interface INotification
{
    void Notify();

    void Notify(string message);
}