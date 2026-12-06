using Dalamud.Plugin.Services;

namespace GameChest;

/// <summary>
/// What the game logic needs from the plugin. Keeps the games free of UI and client calls,
/// so they run in tests with a fake context (GameChest.Tests/TestPluginContext).
/// </summary>
internal interface IPluginContext {
    Configuration Config { get; }

    /// <summary>Null in tests: the simulate-roll buttons feed rolls back through it.</summary>
    RollManager? RollManager { get; }

    IPluginLog Log { get; }

    /// <summary>Name of the local character (the GM), used in announcements.</summary>
    string LocalPlayerName { get; }

    /// <summary>Sends a chat line (channel prefix included). Safe to call from any thread.</summary>
    void SendChat(string text);
}
