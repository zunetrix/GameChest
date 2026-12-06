using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Moq;

namespace GameChest.Tests;

/// <summary>
/// IPluginContext for tests: no client, no UI.
/// Config.Save() is a no-op (mocked IDalamudPluginInterface); chat lines are recorded in <see cref="SentChat"/>.
/// </summary>
internal class TestPluginContext : IPluginContext {
    public Configuration Config { get; }
    public RollManager? RollManager => null;
    public IPluginLog Log { get; } = new Mock<IPluginLog>().Object;
    public string LocalPlayerName => "TestGM";

    public List<string> SentChat { get; } = new();

    public void SendChat(string text) => SentChat.Add(text);

    public TestPluginContext(Action<Configuration>? configure = null) {
        var mockInterface = new Mock<IDalamudPluginInterface>();
        Config = new Configuration();
        Config.Initialize(mockInterface.Object);
        configure?.Invoke(Config);
    }
}
