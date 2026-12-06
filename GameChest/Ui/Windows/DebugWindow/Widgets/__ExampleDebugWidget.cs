namespace GameChest.Debug;

public sealed class ExampleDebugWidget : Widget {
    private readonly Plugin _plugin;

    public ExampleDebugWidget(Plugin plugin) {
        _plugin = plugin;
    }

    public override void Draw() {
        DalamudApi.PluginLog.Debug($"{_plugin.Config.AllowResize}");
    }
}
