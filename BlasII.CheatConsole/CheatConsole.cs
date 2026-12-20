using BlasII.CheatConsole.Commands;
using BlasII.CheatConsole.Commands.Complex;
using BlasII.CheatConsole.Commands.Simple;
using BlasII.Framework.UI;
using BlasII.ModdingAPI;
using BlasII.ModdingAPI.Assets;
using BlasII.ModdingAPI.Helpers;
using Il2CppTGK.Inventory;
using Il2CppTMPro;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace BlasII.CheatConsole;

/// <summary>
/// Adds a console with various debug commands
/// </summary>
public class CheatConsole : BlasIIMod
{
    internal CheatConsole() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }

    private readonly CommandHistory _history = new();
    private readonly HelpCommand _helpCommand = new();

    private RectTransform consoleObject;
    private TextMeshProUGUI consoleText;

    private bool _enabled = false;
    private string _currentText = string.Empty;

    private Sprite _backgroundImage;
    private Image _background;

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
        });

        FileHandler.LoadDataAsSprite("background.png", out _backgroundImage, new ModdingAPI.Files.SpriteImportOptions()
        {
            Border = new Vector4(150, 45, 150, 10),
            Pivot = Vector2.zero
        });
    }

    /// <summary>
    /// Disable console when leaving a scene
    /// </summary>
    protected override void OnSceneUnloaded(string sceneName)
    {
        if (_enabled)
        {
            _enabled = false;
            GetConsoleObject().gameObject.SetActive(false);
        }
    }

    private const int INPUT_HEIGHT = 45;
    private const int TEXT_SIZE = 26;
    private const int X_BORDER = 20;
    private const int Y_BORDER = 5;

    /// <summary>
    /// Process input and update commands
    /// </summary>
    protected override void OnUpdate()
    {
        if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha1))
        {
            _background = UIModder.Create(new RectCreationOptions()
            {
                Name = "Background",
                XRange = new Vector2(0, 0.7f),
                YRange = new Vector2(0, 0.5f),
                Parent = UIModder.Parents.GameLogic,
                Pivot = Vector2.zero,
            }).AddImage(new ImageCreationOptions()
            {
                Sprite = _backgroundImage,
                Type = Image.Type.Tiled,
                Color = new Color(1, 1, 1, 0.8f),
            });

            var upper = UIModder.Create(new RectCreationOptions()
            {
                Name = "UpperText",
                Parent = _background.rectTransform,
                XRange = new Vector2(0, 1),
                YRange = new Vector2(0, 1),
            }).AddText(new TextCreationOptions()
            {
                Alignment = TextAlignmentOptions.TopLeft,
                Font = UIModder.Fonts.Arial,
                FontSize = TEXT_SIZE,
                UseRichText = true,
                WordWrap = true,
            });

            upper.rectTransform.offsetMin = new Vector2(X_BORDER, INPUT_HEIGHT + Y_BORDER);
            upper.rectTransform.offsetMax = new Vector2(-X_BORDER, -Y_BORDER * 2);

            var lower = UIModder.Create(new RectCreationOptions()
            {
                Name = "LowerText",
                Parent = _background.rectTransform,
                XRange = new Vector2(0, 1),
                YRange = new Vector2(0, 0),
            }).AddText(new TextCreationOptions()
            {
                Alignment = TextAlignmentOptions.Left,
                Font = UIModder.Fonts.Arial,
                FontSize = TEXT_SIZE,
                WordWrap = false,
            });

            lower.rectTransform.offsetMin = new Vector2(X_BORDER, Y_BORDER);
            lower.rectTransform.offsetMax = new Vector2(-X_BORDER, INPUT_HEIGHT - Y_BORDER);

            upper.text = "Cheat Console ready for use.  Type help to display a list of commands.\n<#D3D3D3>> help</color>\nAvailable commands: help, health, fervour, guilt\n<#D3D3D3>> health fill</color>\nHealth has been filled to max (320)";
            lower.text = "Begin typing a command...";
            lower.color = Color.gray;
            lower.fontStyle = FontStyles.Italic;
            //lower.text = "slotname set New_rando_test";

            //var upper = UIModder.Create(new RectCreationOptions()
            //{
            //    Name = "UpperText",
            //    Parent = _background.rectTransform,
            //    XRange = new Vector2(0, 1),
            //    YRange = new Vector2(0, 1),
            //}).AddImage();

            //upper.rectTransform.offsetMin = new Vector2(10, LOWER_SIZE + 5);
            //upper.rectTransform.offsetMax = new Vector2(-10, -5);

            //var lower = UIModder.Create(new RectCreationOptions()
            //{
            //    Name = "LowerText",
            //    Parent = _background.rectTransform,
            //    XRange = new Vector2(0, 1),
            //    YRange = new Vector2(0, 0),
            //}).AddImage();

            //lower.rectTransform.offsetMin = new Vector2(10, 5);
            //lower.rectTransform.offsetMax = new Vector2(-10, LOWER_SIZE - 5);
        }

        if (_enabled)
        {
            if (InputHandler.GetKeyDown("PreviousCommand"))
                _currentText = _history.GetPreviousCommand();

            if (InputHandler.GetKeyDown("NextCommand"))
                _currentText = _history.GetNextCommand();

            ProcessKeyInput();
        }

        bool canToggle = _enabled || (!InputHandler.InputBlocked && SceneHelper.GameSceneLoaded);

        if (InputHandler.GetKeyDown("ToggleConsole") && canToggle)
        {
            _enabled = !_enabled;
            GetConsoleObject().gameObject.SetActive(_enabled);

            if (_enabled)
                OnEnable();
            else
                OnDisable();
        }

        foreach (var cmd in CommandRegister.Commands)
        {
            cmd.Update();
        }
    }

    private void OnEnable()
    {
        InputHandler.InputBlocked = true;
        ResetConsole();
    }

    private void OnDisable()
    {
        InputHandler.InputBlocked = false;
    }

    private void ProcessKeyInput()
    {
        foreach (char c in Input.inputString)
        {
            // Backspace
            if (c == '\b')
            {
                if (_currentText.Length > 0)
                    _currentText = _currentText[..^1];
            }
            // Confirm
            else if (c == '\n' || c == '\r')
            {
                if (_currentText.Length > 0)
                {
                    ProcessCommand(_currentText);
                    ResetConsole();
                }
            }
            // Regular character
            else
            {
                if (c != ' ' || _currentText.Length > 0)
                    _currentText += c;
            }
        }

        bool hasText = _currentText.Length > 0;

        consoleText.text = hasText ? _currentText : "Begin typing a command...";
        consoleText.fontStyle = hasText ? FontStyles.Normal : FontStyles.Italic;
        consoleText.color = hasText ? Color.white : Color.gray;
    }

    private void ResetConsole()
    {
        _currentText = string.Empty;
    }

    private void ProcessCommand(string command)
    {
        ModLog.Custom("[CONSOLE] " + command, System.Drawing.Color.White);
        _history.OnEnterCommand(command);

        command = command.Trim();
        if (string.IsNullOrEmpty(command))
        {
            ModLog.Error($"[CONSOLE] No command was entered!");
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
            ModLog.Error($"[CONSOLE] Command '{name}' is not a valid command!");
            _helpCommand.Execute([]);
            return;
        }

        try
        {
            cmd.Execute(args);
        }
        catch (System.Exception ex)
        {
            ModLog.Error($"[CONSOLE] Command '{name}' failed to execute - {ex}");
        }
    }

    private GameObject GetConsoleObject()
    {
        // If console object already exists, return it
        if (consoleObject != null)
            return consoleObject.gameObject;

        // Create console background
        consoleObject = UIModder.Create(new RectCreationOptions()
        {
            Name = "CheatConsole",
            Pivot = Vector2.zero,
            Position = Vector2.zero,
            Size = new Vector2(800, 50),
            XRange = Vector2.zero,
            YRange = Vector2.zero,
        }).AddImage(new ImageCreationOptions()
        {
            Color = new Color(0.15f, 0.15f, 0.15f, 0.9f)
        }).rectTransform;

        // Create console text
        consoleText = UIModder.Create(new RectCreationOptions()
        {
            Name = "Text",
            Parent = consoleObject,
            Position = new Vector2(10, 0),
            Size = new Vector2(790, 50),
        }).AddText(new TextCreationOptions()
        {
            Alignment = TextAlignmentOptions.Left,
            Font = UIModder.Fonts.Arial,
            FontSize = 28,
        });

        consoleObject.gameObject.SetActive(false);
        return consoleObject.gameObject;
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
