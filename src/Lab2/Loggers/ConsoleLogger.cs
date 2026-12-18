namespace Itmo.ObjectOrientedProgramming.Lab2.Loggers;

public class ConsoleLogger : ILogger
{
    public void Log(string text)
    {
        Console.WriteLine(text);
    }
}