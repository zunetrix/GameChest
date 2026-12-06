using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

using Dalamud.Interface;

namespace GameChest;

/// <summary>Page ids of the main window, for <see cref="PluginUi.OpenPage"/> / <see cref="WindowManager.TogglePage"/>.</summary>
public static class Pages {
    public const string Overview = "Overview";

    // games
    public const string PrizeRoll = "PrizeRoll";
    public const string FightGame = "FightGame";
    public const string DeathRoll = "DeathRoll";
    public const string DeathRollTournament = "DeathRollTournament";
    public const string WordGuess = "WordGuess";
    public const string HighRollDuel = "HighRollDuel";
    public const string TavernBrawl = "TavernBrawl";
    public const string DiceRoyale = "DiceRoyale";
    public const string KingOfTheHill = "KingOfTheHill";
    public const string AssassinGame = "AssassinGame";
    public const string DiceBlackjack = "DiceBlackjack";

    // shared tools
    public const string Booking = "Booking";
    public const string Phrases = "Phrases";
    public const string Blocklist = "Blocklist";
    public const string Settings = "Settings";
}

/// <summary>A main window page: sidebar entry plus how to create it.</summary>
/// <param name="WindowSize">Initial size (unscaled) of its own window when detached.</param>
/// <param name="Visible">For games: whether the user shows it (Overview card and sidebar entry). Null = always shown.</param>
internal record MainMenuItemDef(
    string Id,
    string Label,
    FontAwesomeIcon Icon,
    Func<Plugin, Widget> Create,
    Vector2? WindowSize = null,
    Func<Configuration.MainWindowCardSettings, bool>? Visible = null
) {
    public bool IsGame => Visible != null;

    public bool IsVisible(Configuration config) => Visible?.Invoke(config.MainWindowCards) ?? true;
}

internal static class MainMenuRegistry {
    public static readonly IReadOnlyList<MainMenuItemDef> AllItems = [
        new(Pages.Overview, "Overview", FontAwesomeIcon.ThLarge, p => new OverviewWidget(p), new(420, 500)),

        new(Pages.PrizeRoll, "Prize Roll", FontAwesomeIcon.Gift, p => new PrizeRollWidget(p), new(440, 420), c => c.PrizeRoll),
        new(Pages.FightGame, "Fight Club", FontAwesomeIcon.FistRaised, p => new FightGameWidget(p), new(500, 420), c => c.FightGame),
        new(Pages.DeathRoll, "Death Roll", FontAwesomeIcon.Skull, p => new DeathRollWidget(p), new(440, 380), c => c.DeathRoll),
        new(Pages.DeathRollTournament, "DeathRoll Tournament", FontAwesomeIcon.Trophy, p => new DeathRollTournamentWidget(p), new(460, 480), c => c.DeathRollTournament),
        new(Pages.WordGuess, "Word Guess", FontAwesomeIcon.Font, p => new WordGuessWidget(p), new(480, 420), c => c.WordGuess),
        new(Pages.HighRollDuel, "High Roll Duel", FontAwesomeIcon.DiceSix, p => new HighRollDuelWidget(p), new(420, 380), c => c.HighRollDuel),
        new(Pages.TavernBrawl, "Tavern Brawl", FontAwesomeIcon.Beer, p => new TavernBrawlWidget(p), new(420, 400), c => c.TavernBrawl),
        new(Pages.DiceRoyale, "Dice Royale", FontAwesomeIcon.Dice, p => new DiceRoyaleWidget(p), new(440, 400), c => c.DiceRoyale),
        new(Pages.KingOfTheHill, "King of the Hill", FontAwesomeIcon.Crown, p => new KingOfTheHillWidget(p), new(420, 380), c => c.KingOfTheHill),
        new(Pages.AssassinGame, "Assassin Game", FontAwesomeIcon.UserSecret, p => new AssassinGameWidget(p), new(460, 420), c => c.AssassinGame),
        new(Pages.DiceBlackjack, "Dice Blackjack", FontAwesomeIcon.Coins, p => new DiceBlackjackWidget(p), new(480, 400), c => c.DiceBlackjack),

        new(Pages.Booking, "Booking Manager", FontAwesomeIcon.BookOpen, p => new BookingManagerWidget(p), new(480, 420)),
        new(Pages.Phrases, "Game Phrases", FontAwesomeIcon.ClipboardList, p => new GamePhrasesWidget(p), new(700, 500)),
        new(Pages.Blocklist, "Blocklist", FontAwesomeIcon.Ban, p => new BlocklistWidget(p), new(350, 350)),
        new(Pages.Settings, "Settings", FontAwesomeIcon.Cog, p => new SettingsWidget(p), new(450, 480)),
    ];

    public static IEnumerable<MainMenuItemDef> Games => AllItems.Where(i => i.IsGame);

    private static readonly Dictionary<string, MainMenuItemDef> ItemsById =
        AllItems.ToDictionary(i => i.Id, StringComparer.OrdinalIgnoreCase);

    public static bool TryGetDef(string id, out MainMenuItemDef def) =>
        ItemsById.TryGetValue(id, out def!);
}
