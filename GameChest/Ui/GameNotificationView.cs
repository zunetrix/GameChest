using System.Runtime.CompilerServices;

namespace GameChest;

/// <summary>Draws a game's <see cref="GameNotification"/> as a ZuneCommon <see cref="MessageBanner"/> (timed, colored by kind).</summary>
internal static class GameNotificationView {
    private sealed class BannerState {
        public readonly MessageBanner Banner = new();
        public int Version;
    }

    private static readonly ConditionalWeakTable<GameNotification, BannerState> States = new();

    public static void Draw(this GameNotification notification) {
        var state = States.GetOrCreateValue(notification);
        if (state.Version != notification.Version) {
            state.Version = notification.Version;
            switch (notification.Kind) {
                case NotificationKind.Success: state.Banner.ShowSuccess(notification.Text); break;
                case NotificationKind.Warning: state.Banner.ShowWarning(notification.Text); break;
                case NotificationKind.Error: state.Banner.ShowError(notification.Text); break;
                default: state.Banner.Show(notification.Text); break;
            }
            if (string.IsNullOrEmpty(notification.Text))
                state.Banner.Clear();
        }

        state.Banner.Draw();
    }
}
