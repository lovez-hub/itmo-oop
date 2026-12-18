namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Presentations;

public class ConsolePresentation : IPresentation
{
    public void ShowInfo(string text)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ {text}");
        Console.ResetColor();
    }

    public string? ReadInput()
    {
        return Console.ReadLine();
    }

    public void ClearScreen()
    {
        Console.Clear();
    }

    public void ShowError(string text)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public void ShowTree(string text)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(text);
        Console.WriteLine("✓ Tree displayed successfully");
        Console.ResetColor();
    }

    public void ShowContent(string text)
    {
        Console.WriteLine(text);
    }

    public void ShowText(string text)
    {
        Console.Write(text);
    }
}