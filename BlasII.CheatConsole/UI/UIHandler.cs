using BlasII.Framework.UI;
using BlasII.ModdingAPI;
using BlasII.ModdingAPI.Files;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlasII.CheatConsole.UI;

internal class UIHandler
{
    private Image _consoleImage;
    private TextMeshProUGUI _inputText;
    private TextMeshProUGUI _resultText;

    private readonly Sprite _consoleSprite;

    public UIHandler(FileHandler file)
    {
        file.LoadDataAsSprite("background.png", out _consoleSprite, new SpriteImportOptions()
        {
            Border = new Vector4(150, 45, 150, 10),
            Pivot = Vector2.zero
        });
    }

    public void ShowConsole()
    {
        ModLog.Info("Showing console UI");

        if (_consoleImage == null)
            CreateUI();

        _consoleImage.gameObject.SetActive(true);
    }

    public void HideConsole()
    {
        if (_consoleImage != null)
        {
            ModLog.Info("Hiding console UI");
            _consoleImage.gameObject.SetActive(false);
        }
    }

    private void CreateUI()
    {
        _consoleImage = UIModder.Create(new RectCreationOptions()
        {
            Name = "Background",
            XRange = new Vector2(0, 0.7f),
            YRange = new Vector2(0, 0.5f),
            Parent = UIModder.Parents.GameLogic,
            Pivot = Vector2.zero,
        }).AddImage(new ImageCreationOptions()
        {
            Sprite = _consoleSprite,
            Type = Image.Type.Tiled,
            Color = new Color(1, 1, 1, 0.8f),
        });

        _resultText = UIModder.Create(new RectCreationOptions()
        {
            Name = "UpperText",
            Parent = _consoleImage.rectTransform,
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

        _resultText.rectTransform.offsetMin = new Vector2(X_BORDER, INPUT_HEIGHT + Y_BORDER);
        _resultText.rectTransform.offsetMax = new Vector2(-X_BORDER, -Y_BORDER * 2);

        _inputText = UIModder.Create(new RectCreationOptions()
        {
            Name = "LowerText",
            Parent = _consoleImage.rectTransform,
            XRange = new Vector2(0, 1),
            YRange = new Vector2(0, 0),
        }).AddText(new TextCreationOptions()
        {
            Alignment = TextAlignmentOptions.Left,
            Font = UIModder.Fonts.Arial,
            FontSize = TEXT_SIZE,
            WordWrap = false,
        });

        _inputText.rectTransform.offsetMin = new Vector2(X_BORDER, Y_BORDER);
        _inputText.rectTransform.offsetMax = new Vector2(-X_BORDER, INPUT_HEIGHT - Y_BORDER);

        _resultText.text = "Cheat Console ready for use.  Type help to display a list of commands.\n<#D3D3D3>> help</color>\nAvailable commands: help, health, fervour, guilt\n<#D3D3D3>> health fill</color>\nHealth has been filled to max (320)";
        _inputText.text = "Begin typing a command...";
        _inputText.color = Color.gray;
        _inputText.fontStyle = FontStyles.Italic;
    }

    private const int INPUT_HEIGHT = 45;
    private const int TEXT_SIZE = 26;
    private const int X_BORDER = 20;
    private const int Y_BORDER = 5;
}
