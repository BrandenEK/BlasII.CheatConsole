using BlasII.ModdingAPI.Files;
using UnityEngine;

namespace BlasII.CheatConsole.Handlers;

internal class NotificationHandler
{
    private readonly Sprite _backgroundSprite;

    public NotificationHandler(FileHandler file)
    {
        file.LoadDataAsSprite("background-notification.png", out _backgroundSprite, new SpriteImportOptions()
        {
            Border = new Vector4(150, 16, 150, 16),
            Pivot = Vector2.zero
        });
    }
}
