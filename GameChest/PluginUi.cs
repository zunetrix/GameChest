using System;

using GameChest.Debug;

namespace GameChest;

/// <summary>
/// Owns the plugin's windows through ZuneCommon's <see cref="WindowManager"/>.
/// Games and shared tools are pages of <see cref="MainWindow"/> (sidebar), each detachable into its own window;
/// per-game settings and the question list stay as plain windows, created on first use.
/// </summary>
public class PluginUi : IDisposable {
    public WindowManager Windows { get; }

    public PluginUi(Plugin plugin) {
        Windows = new WindowManager(Plugin.Name, plugin.Config) {
            DrawCondition = () => DalamudApi.PlayerState.IsLoaded,
        };

        // per-game settings windows
        Windows.Register(() => new FightGameSettingsWindow(plugin));
        Windows.Register(() => new PrizeRollSettingsWindow(plugin));
        Windows.Register(() => new DeathRollSettingsWindow(plugin));
        Windows.Register(() => new DeathRollTournamentSettingsWindow(plugin));
        Windows.Register(() => new WordGuessSettingsWindow(plugin));
        Windows.Register(() => new HighRollDuelSettingsWindow(plugin));
        Windows.Register(() => new TavernBrawlSettingsWindow(plugin));
        Windows.Register(() => new DiceRoyaleSettingsWindow(plugin));
        Windows.Register(() => new KingOfTheHillSettingsWindow(plugin));
        Windows.Register(() => new AssassinGameSettingsWindow(plugin));
        Windows.Register(() => new DiceBlackjackSettingsWindow(plugin));

        // other windows
        Windows.Register(() => new WordGuessQuestionListWindow(plugin));
        Windows.Register(() => new DebugWindow(plugin, Windows));

        // last and eager: it installs the page handlers used by OpenPage / TogglePage
        Windows.Register(() => new MainWindow(plugin, Windows), eager: true);
    }

    public MainWindow MainWindow => Windows.Get<MainWindow>();

    public void ToggleMainWindow() => Windows.Toggle<MainWindow>();

    public void ToggleSettings() => Windows.TogglePage(Pages.Settings);

    /// <summary>Shows a page in the main window, or in its own window if the user detached it.</summary>
    public void OpenPage(string pageId) => Windows.OpenPage(pageId);

    public void TogglePage(string pageId) => Windows.TogglePage(pageId);

    /// <summary>Opens the Game Phrases page on the given game (and category).</summary>
    public void OpenPhrases(GameMode mode, string? categoryId = null) {
        GamePhrasesWidget.SelectOnShow(mode, categoryId);
        Windows.OpenPage(Pages.Phrases);
    }

    public void Draw() => Windows.Draw();

    public void Dispose() => Windows.Dispose();
}
