namespace Itmo.ObjectOrientedProgramming.Lab2.Loggers;

public class FileLogger : ILogger
{
    private readonly string _filePath;
    private readonly bool _append;

    public FileLogger(string filePath, bool append = false)
    {
        _filePath = filePath;
        _append = append;
    }

    public void Log(string text)
    {
        if (_append)
        {
            File.AppendAllText(_filePath, text + "\n");
        }
        else
        {
            File.WriteAllText(_filePath, text + "\n");
        }
    }
}