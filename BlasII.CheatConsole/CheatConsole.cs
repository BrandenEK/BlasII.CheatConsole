using BlasII.CheatConsole.Commands;
using BlasII.CheatConsole.Commands.Complex;
using BlasII.CheatConsole.Commands.Simple;
using BlasII.CheatConsole.Handlers;
using BlasII.ModdingAPI;
using BlasII.ModdingAPI.Assets;
using BlasII.ModdingAPI.Helpers;
using Il2CppTGK.Inventory;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BlasII.CheatConsole;

/// <summary>
/// Adds a console with various debug commands
/// </summary>
public class CheatConsole : BlasIIMod
{
    internal CheatConsole() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }

    private readonly HelpCommand _helpCommand = new();

    private bool _enabled = false;

    private HistoryHandler _historyHandler;
    private LogHandler _logHandler;
    private NotificationHandler _notificationHandler;
    private TextHandler _textHandler;
    private UIHandler _uiHandler;

    /// <summary>
    /// Register and initialize handlers
    /// </summary>
    protected override void OnInitialize()
    {
        InputHandler.RegisterDefaultKeybindings(new Dictionary<string, KeyCode>()
        {
            { "ToggleConsole", KeyCode.Backslash },
            { "PreviousCommand", KeyCode.UpArrow },
            { "NextCommand", KeyCode.DownArrow },
            { "ScrollUp", KeyCode.PageUp },
            { "ScrollDown", KeyCode.PageDown },
        });

        _historyHandler = new HistoryHandler();
        _logHandler = new LogHandler();
        _notificationHandler = new NotificationHandler(FileHandler);
        _textHandler = new TextHandler();
        _uiHandler = new UIHandler(FileHandler);
    }

    /// <summary>
    /// Disable console when leaving a scene
    /// </summary>
    protected override void OnSceneUnloaded(string sceneName)
    {
        if (_enabled)
        {
            _enabled = false;
            _uiHandler.HideConsole();
        }
    }

    /// <summary>
    /// Clear log history when exiting the game
    /// </summary>
    protected override void OnExitGame()
    {
        _logHandler.ResetLogs();
    }

    /// <summary>
    /// Process input and update commands
    /// </summary>
    protected override void OnUpdate()
    {
        if (_enabled)
        {
            if (InputHandler.GetKeyDown("PreviousCommand"))
            {
                string command = _historyHandler.GetPreviousCommand();
                _textHandler.UpdateText(command);
                _uiHandler.UpdateInputText(command);
            }
            else if (InputHandler.GetKeyDown("NextCommand"))
            {
                string command = _historyHandler.GetNextCommand();
                _textHandler.UpdateText(command);
                _uiHandler.UpdateInputText(command);
            }

            if (InputHandler.GetKey("ScrollUp"))
            {
                _uiHandler.ScrollResultByAmount(1);
            }
            else if (InputHandler.GetKey("ScrollDown"))
            {
                _uiHandler.ScrollResultByAmount(-1);
            }

            _textHandler.ProcessKeyInput();
        }

        bool canToggle = _enabled || (!InputHandler.InputBlocked && SceneHelper.GameSceneLoaded);

        if (InputHandler.GetKeyDown("ToggleConsole") && canToggle)
        {
            _enabled = !_enabled;

            if (_enabled)
                OnConsoleOpened();
            else
                OnConsoleClosed();
        }

        foreach (var cmd in CommandRegister.Commands)
        {
            cmd.Update();
        }
    }

    private void OnConsoleOpened()
    {
        InputHandler.InputBlocked = true;

        _uiHandler.ShowConsole();
        _uiHandler.UpdateResultText(_logHandler.CalculateLogText());
        _uiHandler.ScrollResultToBottom();
        _textHandler.UpdateText(string.Empty);
        _historyHandler.ResetIndex();
    }

    private void OnConsoleClosed()
    {
        InputHandler.InputBlocked = false;

        _uiHandler.HideConsole();
        _uiHandler.ScrollResultToBottom();
        _textHandler.UpdateText(string.Empty);
        _historyHandler.ResetIndex();
    }

    internal void OnInputChanged(string text)
    {
        _uiHandler.UpdateInputText(text);
    }

    internal void OnCommandEntered(string command)
    {
        _uiHandler.UpdateInputText(string.Empty);
        _historyHandler.StoreCommand(command);
        _historyHandler.ResetIndex();
        _logHandler.LogCommand(command);
        _uiHandler.UpdateResultText(_logHandler.CalculateLogText());
        _uiHandler.ScrollResultToBottom();

        // Move this to a command handler ?
        ProcessCommand(command);
    }

    internal void OnInfoLogged(string text)
    {
        _logHandler.LogInfo(text);
        _uiHandler.UpdateResultText(_logHandler.CalculateLogText());
    }

    internal void OnErrorLogged(string text)
    {
        _logHandler.LogError(text);
        _uiHandler.UpdateResultText(_logHandler.CalculateLogText());
    }

    /// <summary>
    /// Executes the specified command
    /// </summary>
    private void ProcessCommand(string command)
    {
        command = command.Trim();
        if (string.IsNullOrEmpty(command))
        {
            OnErrorLogged("No command was entered!");
            return;
        }

        var parts = Regex.Matches(command, @"[\""].+?[\""]|[^ ]+")
                .Cast<Match>()
                .Select(x => x.Value.Trim('"'));
        string name = parts.First().ToLower();
        string[] args = parts.Skip(1).ToArray();

        ModBaseCommand cmd = CommandRegister.Commands.FirstOrDefault(x => x.Name == name);
        if (cmd == null)
        {
            OnErrorLogged($"Command '{name}' is not a valid command!");
            _helpCommand.Execute([]);
            return;
        }

        try
        {
            cmd.Execute(args);
        }
        catch (System.Exception ex)
        {
            OnErrorLogged($"Command '{name}' failed to execute - {ex}");
        }
    }

    /// <summary>
    /// Register all built-in commands
    /// </summary>
    protected override void OnRegisterServices(ModServiceProvider provider)
    {
        provider.RegisterCommand(_helpCommand);

        provider.RegisterCommand(new ItemCommand<RosaryBeadItemID>("bead", AssetStorage.Beads));
        provider.RegisterCommand(new ItemCommand<FigureItemID>("figure", AssetStorage.Figures));
        provider.RegisterCommand(new ItemCommand<PrayerItemID>("prayer", AssetStorage.Prayers));
        provider.RegisterCommand(new ItemCommand<QuestItemID>("questitem", AssetStorage.QuestItems));

        provider.RegisterCommand(new AbilityCommand());
        provider.RegisterCommand(new WeaponCommand());

        provider.RegisterCommand(new RangeStatCommand("health", "Health"));
        provider.RegisterCommand(new RangeStatCommand("fervour", "Fervour"));
        provider.RegisterCommand(new RangeStatCommand("flask", "Flask"));
        provider.RegisterCommand(new ValueStatCommand("tears", "Tears"));
        provider.RegisterCommand(new ValueStatCommand("marks", "Orbs"));
        provider.RegisterCommand(new ValueStatCommand("emarks", "DLC2Coins"));
        provider.RegisterCommand(new ValueStatCommand("pmarks", "MarksPreceptor"));
        provider.RegisterCommand(new ModifyStatCommand("attack", "BasePhysicalattack"));
        provider.RegisterCommand(new ModifyStatCommand("defense", "GlobalDefense"));
        provider.RegisterCommand(new GuiltCommand());

        provider.RegisterCommand(new MapCommand());
        provider.RegisterCommand(new PrieDieuCommand());
        provider.RegisterCommand(new QuestCommand());
        provider.RegisterCommand(new ServantCommand());
        provider.RegisterCommand(new SkinCommand());

        provider.RegisterCommand(new GodmodeCommand());
        provider.RegisterCommand(new LoadCommand());
    }
}
