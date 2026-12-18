namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Presentations;

public interface IPresentation
{
    void ShowInfo(string text);

    void ShowText(string text);

    string? ReadInput();

    void ClearScreen();

    void ShowError(string text);

    void ShowTree(string text);

    void ShowContent(string text);
}