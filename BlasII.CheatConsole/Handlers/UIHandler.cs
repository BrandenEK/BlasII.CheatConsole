using BlasII.Framework.UI;
using BlasII.ModdingAPI;
using BlasII.ModdingAPI.Files;
using Il2CppTMPro;
using MelonLoader;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlasII.CheatConsole.Handlers;

/// <summary>
/// Handles displaying and updating the UI
/// </summary>
internal class UIHandler
{
    private Image _consoleImage;
    private TextMeshProUGUI _inputText;
    private TextMeshProUGUI _resultText;
    private ScrollRect _resultScroll;

    private readonly Sprite _backgroundSprite;

    public UIHandler(FileHandler file)
    {
        file.LoadDataAsSprite("background-console.png", out _backgroundSprite, new SpriteImportOptions()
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

        UpdateInputText(string.Empty);
        _consoleImage.gameObject.SetActive(true);
    }

    public void HideConsole()
    {
        if (_consoleImage != null)
        {
            ModLog.Info("Hiding console UI");

            _consoleImage.gameObject.SetActive(false);
            UpdateInputText(string.Empty);
        }
    }

    public void UpdateInputText(string text)
    {
        if (_consoleImage == null)
            throw new System.Exception("UI has not been created yet!");

        bool hasText = text.Length > 0;

        _inputText.text = hasText ? text : "Begin typing a command...";
        _inputText.fontStyle = hasText ? FontStyles.Normal : FontStyles.Italic;
        _inputText.color = hasText ? Color.white : Color.gray;
    }

    public void UpdateResultText(string text)
    {
        if (_consoleImage == null)
            throw new System.Exception("UI has not been created yet!");

        _resultText.text = text;
    }

    public void ScrollResultByAmount(float input)
    {
        if (_consoleImage == null)
            throw new System.Exception("UI has not been created yet!");

        float scrollableHeight = _resultScroll.content.rect.height - _resultScroll.viewport.rect.height;
        if (scrollableHeight <= 0f)
            return;

        float delta = (input * SCROLL_PIXELS_PER_SECOND * Time.unscaledDeltaTime) / scrollableHeight;
        _resultScroll.verticalNormalizedPosition = Mathf.Clamp01(_resultScroll.verticalNormalizedPosition + delta);
    }

    public void ScrollResultToBottom()
    {
        if (_consoleImage == null)
            throw new System.Exception("UI has not been created yet!");

        MelonCoroutines.Start(ScrollResultToBottomCoroutine());
    }

    private IEnumerator ScrollResultToBottomCoroutine()
    {
        yield return new WaitForEndOfFrame();
        _resultScroll.verticalNormalizedPosition = 0;
    }

    private void CreateUI()
    {
        _consoleImage = UIModder.Create(new RectCreationOptions()
        {
            Name = "Background",
            AnchorX = new Vector2(0, 0.7f),
            AnchorY = new Vector2(0, 0.5f),
            Parent = UIModder.Parents.GameLogic,
            Pivot = Vector2.zero,
        }).AddImage(new ImageCreationOptions()
        {
            Sprite = _backgroundSprite,
            Type = Image.Type.Tiled,
            Color = new Color(1, 1, 1, 0.8f),
        });

        var resultParent = UIModder.Create(new RectCreationOptions()
        {
            Name = "UpperParent",
            Parent = _consoleImage.rectTransform,
            AnchorX = new Vector2(0, 1),
            AnchorY = new Vector2(0, 1),
            OffsetX = new Vector2(X_BORDER, -X_BORDER),
            OffsetY = new Vector2(INPUT_HEIGHT + Y_BORDER, -Y_BORDER * 2),
        });

        _resultText = UIModder.Create(new RectCreationOptions()
        {
            Name = "UpperText",
            Parent = resultParent,
            Pivot = new Vector2(0, 1),
            AnchorX = new Vector2(0, 1),
            AnchorY = new Vector2(0, 1),
            OffsetX = Vector2.zero,
            OffsetY = Vector2.zero,
        }).AddText(new TextCreationOptions()
        {
            Alignment = TextAlignmentOptions.TopLeft,
            Font = UIModder.Fonts.Arial,
            FontSize = TEXT_SIZE,
            UseRichText = true,
            OverflowMode = TextOverflowModes.Overflow,
            WordWrap = true,
        });

        _inputText = UIModder.Create(new RectCreationOptions()
        {
            Name = "LowerText",
            Parent = _consoleImage.rectTransform,
            AnchorX = new Vector2(0, 1),
            AnchorY = new Vector2(0, 0),
            OffsetX = new Vector2(X_BORDER, -X_BORDER),
            OffsetY = new Vector2(Y_BORDER, INPUT_HEIGHT - Y_BORDER),
        }).AddText(new TextCreationOptions()
        {
            Alignment = TextAlignmentOptions.Left,
            Font = UIModder.Fonts.Arial,
            FontSize = TEXT_SIZE,
            WordWrap = false,
        });

        _resultScroll = resultParent.gameObject.AddComponent<ScrollRect>();
        _resultScroll.horizontal = false;
        _resultScroll.horizontalScrollbar = null;
        _resultScroll.vertical = true;
        _resultScroll.verticalScrollbar = null;
        _resultScroll.content = _resultText.rectTransform;
        _resultScroll.viewport = _resultScroll.rectTransform;
        _resultScroll.movementType = ScrollRect.MovementType.Clamped;
        
        resultParent.gameObject.AddComponent<RectMask2D>();

        var fit = _resultText.gameObject.AddComponent<ContentSizeFitter>();
        fit.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    private const int INPUT_HEIGHT = 45;
    private const int TEXT_SIZE = 26;
    private const int X_BORDER = 20;
    private const int Y_BORDER = 5;
    private const int SCROLL_PIXELS_PER_SECOND = 750;
}
