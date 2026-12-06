using System;

using Dalamud.Plugin.Services;

using GameChest.Extensions;

namespace GameChest;

/// <summary>Entry point of every detected roll: drops blocked players, then hands the roll to the active games.</summary>
public class RollManager {
    private readonly Configuration _config;
    private readonly GameManager _games;
    private readonly IPluginLog _log;

    internal RollManager(Configuration config, GameManager games, IPluginLog log) {
        _config = config;
        _games = games;
        _log = log;
    }

    public void ProcessIncomingRollMessage(string fullName, int result, int outOf) {
        if (!_games.AnyGameActive)
            return;

        if (_config.IsBlockListActive && _config.Blocklist.ContainsPlayer(fullName)) {
            foreach (var game in _games.AllGames)
                if (game.IsRegistering) game.Notification.ShowError($"Player {fullName} attempted to roll but is on the blocklist");
            return;
        }

        var roll = new Roll(fullName, result, outOf);

        _log.Debug($"Roll: {fullName} [{result}/{outOf}]");
        _games.ProcessRoll(roll);
    }
}

public class Roll {
    public string PlayerName;
    public int Result;
    public int OutOf;
    public DateTime At { get; } = DateTime.Now;

    private Roll(string name) {
        PlayerName = name;
    }

    public Roll(string fullName, int roll, int outOf) {
        PlayerName = fullName;
        Result = roll;
        OutOf = outOf != 0 ? outOf : -1;
    }

    public static Roll Dummy(string name = "Unknown") => new(name);
}
