using BlasII.ModdingAPI;
using System.Collections.Generic;
using System.Text;

namespace BlasII.CheatConsole.Handlers;

/// <summary>
/// Handles logging all commands and outputs
/// </summary>
internal class LogHandler
{
    private readonly List<string> _log = new();

    public LogHandler()
    {
        _log.Add("Cheat Console ready for use.  Type help to display a list of commands.");
    }

    public string CalculateLogText()
    {
        var sb = new StringBuilder();

        foreach (var line in _log)
            sb.AppendLine(line);

        return sb.ToString();
    }

    public void LogCommand(string text)
    {
        ModLog.Info($"[CONSOLE] > {text}");
        AddLog($"<{GRAY_COLOR}>> {text}</color>");
    }

    public void LogInfo(string text)
    {
        ModLog.Info($"[CONSOLE] {text}");
        AddLog(text);
    }

    public void LogError(string text)
    {
        ModLog.Error($"[CONSOLE] > {text}");
        AddLog($"<{RED_COLOR}>{text}</color>");
    }

    private void AddLog(string text)
    {
        _log.Add(text);
    }

    private const int MAX_LOGS = 250;
    private const string GRAY_COLOR = "#AAAAAA";
    private const string RED_COLOR = "#CC0000";
}
