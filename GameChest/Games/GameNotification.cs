namespace GameChest;

public enum NotificationKind { Info, Success, Warning, Error }

/// <summary>
/// Last notice a game raised for the GM (e.g. a blocked player tried to join). Plain state, no UI:
/// the game window shows it (see GameNotificationView) and notices when <see cref="Version"/> changes.
/// </summary>
public sealed class GameNotification {
    public string Text { get; private set; } = string.Empty;
    public NotificationKind Kind { get; private set; }

    /// <summary>Incremented on every change, so a viewer can tell a repeated message from an old one.</summary>
    public int Version { get; private set; }

    public void Show(string text, NotificationKind kind = NotificationKind.Info) {
        Text = text;
        Kind = kind;
        Version++;
    }

    public void ShowSuccess(string text) => Show(text, NotificationKind.Success);
    public void ShowWarning(string text) => Show(text, NotificationKind.Warning);
    public void ShowError(string text) => Show(text, NotificationKind.Error);

    public void Clear() => Show(string.Empty);
}
