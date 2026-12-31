using UnityEngine;

namespace BlasII.CheatConsole.Handlers;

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

    public void ProcessKeyInput()
    {
        foreach (char c in Input.inputString)
        {
            // Backspace
            if (c == '\b')
            {
                if (_currentText.Length > 0)
                {
                    _currentText = _currentText[..^1];
                    Main.CheatConsole.OnInputChanged(_currentText);
                }
            }
            // Confirm
            else if (c == '\n' || c == '\r')
            {
                if (_currentText.Length > 0)
                {
                    Main.CheatConsole.OnCommandEntered(_currentText);
                    _currentText = string.Empty;
                }
            }
            // Regular character
            else
            {
                if (c != ' ' || _currentText.Length > 0)
                {
                    _currentText += c;
                    Main.CheatConsole.OnInputChanged(_currentText);
                }
            }
        }
    }
}
