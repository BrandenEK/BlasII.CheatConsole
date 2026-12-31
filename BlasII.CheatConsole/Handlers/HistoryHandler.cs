using System.Collections.Generic;

namespace BlasII.CheatConsole.Handlers;

/// <summary>
/// Handles the history of commands that have been entered
/// </summary>
public class HistoryHandler
{
    private readonly List<string> _pastCommands = new();

    private int _currIdx = -1;

    /// <summary>
    /// Logic whenever a command is entered
    /// </summary>
    public void OnEnterCommand(string command)
    {
        _currIdx = -1;
        _pastCommands.Insert(0, command);

        if (_pastCommands.Count > MAX_COMMANDS)
            _pastCommands.RemoveAt(MAX_COMMANDS);
    }

    /// <summary>
    /// Retrieves the previous command in the history
    /// </summary>
    public string GetPreviousCommand()
    {
        if (_pastCommands.Count == 0)
            return string.Empty;

        _currIdx = _currIdx >= _pastCommands.Count - 1 ? _pastCommands.Count - 1 : _currIdx + 1;
        return _pastCommands[_currIdx];
    }

    /// <summary>
    /// Retrieves the next command in the history
    /// </summary>
    public string GetNextCommand()
    {
        if (_pastCommands.Count == 0)
            return string.Empty;

        _currIdx = _currIdx <= 0 ? 0 : _currIdx - 1;
        return _pastCommands[_currIdx];
    }

    /// <summary>
    /// Resets the command history index
    /// </summary>
    public void ResetIndex()
    {
        _currIdx = -1;
    }

    private const int MAX_COMMANDS = 10;
}
