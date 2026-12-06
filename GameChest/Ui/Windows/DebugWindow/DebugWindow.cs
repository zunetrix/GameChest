using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;

namespace GameChest.Debug;

public class DebugWindow : ThemedWindow {
    private readonly WidgetManager _widgetManager;
    private readonly SidebarNav _nav = new("GcDebug", 180f);

    internal DebugWindow(Plugin plugin, WindowManager windows) : base($"{Plugin.Name} Debug###DebugWindow") {
        Size = ImGuiHelpers.ScaledVector2(550, 450);
        SizeCondition = ImGuiCond.FirstUseEver;

        _widgetManager = new WidgetManager(nameof(DebugWindow), windows);
        _widgetManager.Add("General", "General", FontAwesomeIcon.InfoCircle, () => new GeneralDebugWidget());
    }

    public override void OnClose() {
        _widgetManager.HideCurrent();
        base.OnClose();
    }

    public override void Draw() {
        var clicked = _nav.Draw(_widgetManager.ToNavItems(), _widgetManager.CurrentId);
        if (clicked != null)
            _widgetManager.Show(clicked);

        using var content = ImRaii.Child("##DebugContent", default, false, ImGuiWindowFlags.HorizontalScrollbar);
        if (content)
            _widgetManager.DrawCurrent();
    }
}
