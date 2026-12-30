using System;

namespace BlasII.CheatConsole.Text;

/// <summary>
/// Handles modifying the player input text
/// </summary>
internal class TextHandler
{
    private string _currentText = string.Empty;

    public void UpdateText(string text)
    {
        _currentText = text;
    }

    public string GetCurrentText()
    {
        return _currentText;
    }
}
