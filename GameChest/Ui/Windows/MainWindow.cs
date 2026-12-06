using System;
using System.Collections.Generic;
using System.Numerics;

using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;

using GameChest.Debug;
using GameChest.Resources;

namespace GameChest;

/// <summary>
/// Hub window: sidebar with the overview, every game and the shared tools; the selected page on the right.
/// Any page can be moved to its own window (header button) and docked back.
/// </summary>
public class MainWindow : ThemedWindow {
    private Plugin Plugin { get; }
    private WindowManager Windows { get; }

    private static readonly Version Version = typeof(MainWindow).Assembly.GetName().Version;

    private string _selectedPage = Pages.Overview;
    private readonly SidebarNav _nav = new("GcMainWindow", 190f);
    private readonly List<SidebarNav.Item> _navItems = new();

    // one page per MainMenuRegistry entry (same ids)
    private readonly WidgetManager _widgetManager;

    internal MainWindow(Plugin plugin, WindowManager windows) : base($"{Plugin.Name} {Version}###GameChestMainWindow") {
        Plugin = plugin;
        Windows = windows;

        Size = ImGuiHelpers.ScaledVector2(760, 520);
        SizeCondition = ImGuiCond.FirstUseEver;
        SizeConstraints = new WindowSizeConstraints {
            MinimumSize = ImGuiHelpers.ScaledVector2(300, 200),
        };

        _widgetManager = new WidgetManager(nameof(MainWindow), windows);
        foreach (var def in MainMenuRegistry.AllItems) {
            var create = def.Create;
            _widgetManager.Add(def.Id, def.Label, def.Icon, () => create(plugin), def.WindowSize);
        }
        windows.SetPageHandler(ShowPage);
        windows.SetPageWindowHandler(TogglePageWindow);

        UpdateWindowConfig();
    }

    public override void PreDraw() {
        Flags = ImGuiWindowFlags.None;
        if (!Plugin.Config.AllowMovement) Flags |= ImGuiWindowFlags.NoMove;
        if (!Plugin.Config.AllowResize) Flags |= ImGuiWindowFlags.NoResize;
        EnsureValidSelectedPage();
        base.PreDraw();
    }

    public override void OnClose() {
        _widgetManager.HideCurrent();
        base.OnClose();
    }

    public override void Draw() {
        DrawSidebar();

        using var content = ImRaii.Child("##GcHubContent", new Vector2(0, -1), false);
        if (!content) return;

        if (_widgetManager.Show(_selectedPage))
            _widgetManager.DrawCurrent();
    }

    private void DrawSidebar() {
        _navItems.Clear();
        foreach (var def in MainMenuRegistry.AllItems) {
            if (!def.IsVisible(Plugin.Config)) continue;
            var entry = _widgetManager.Find(def.Id);
            _navItems.Add(entry != null ? _widgetManager.ToNavItem(entry) : new SidebarNav.Item(def.Id, def.Label, def.Icon));
        }

        var clicked = _nav.Draw(_navItems, _selectedPage);
        if (clicked == null) return;

        SelectPage(clicked);

        // a detached page lives in its own window: clicking it shows that window
        var page = _widgetManager.Find(clicked);
        if (page != null && _widgetManager.IsDetached(page))
            _widgetManager.OpenWindow(page);
    }

    private void SelectPage(string pageId) {
        if (_selectedPage.Equals(pageId, StringComparison.OrdinalIgnoreCase)) return;

        _selectedPage = pageId;
        if (!_widgetManager.Show(pageId))
            _widgetManager.HideCurrent();
    }

    /// <summary>The selected game was hidden in "Visible Games": fall back to the overview.</summary>
    private void EnsureValidSelectedPage() {
        if (MainMenuRegistry.TryGetDef(_selectedPage, out var def) && def.IsVisible(Plugin.Config))
            return;
        SelectPage(Pages.Overview);
    }

    /// <summary>
    /// <see cref="WindowManager.OpenPage"/> / <see cref="WindowManager.TogglePage"/>: a detached page (or a hidden game)
    /// opens in its own window, any other is selected in this window.
    /// </summary>
    private bool ShowPage(string pageId, bool toggle) {
        var entry = _widgetManager.Find(pageId);
        if (entry == null || !MainMenuRegistry.TryGetDef(pageId, out var def))
            return false;

        if (_widgetManager.IsDetached(entry) || !def.IsVisible(Plugin.Config)) {
            if (toggle && _widgetManager.IsWindowOpen(entry))
                _widgetManager.CloseWindow(entry);
            else
                _widgetManager.OpenWindow(entry);
            return true;
        }

        if (toggle && IsOpen && _selectedPage.Equals(pageId, StringComparison.OrdinalIgnoreCase)) {
            IsOpen = false;
            return true;
        }

        SelectPage(entry.Id);
        IsOpen = true;
        BringToFront();
        return true;
    }

    /// <summary><see cref="WindowManager.TogglePageWindow"/>: detaches the page (saved) and opens its window, or closes the window if open.</summary>
    private bool TogglePageWindow(string pageId) {
        var entry = _widgetManager.Find(pageId);
        if (entry == null)
            return false;

        if (!_widgetManager.IsDetached(entry))
            _widgetManager.Detach(entry);
        else if (_widgetManager.IsWindowOpen(entry))
            _widgetManager.CloseWindow(entry);
        else
            _widgetManager.OpenWindow(entry);
        return true;
    }

    internal void UpdateWindowConfig() {
        RespectCloseHotkey = Plugin.Config.AllowCloseWithEscape;

        TitleBarButtons.Clear();
        if (!Plugin.Config.ShowSettingsButton) return;

        TitleBarButtons.Add(new TitleBarButton {
            AvailableClickthrough = false,
            Icon = FontAwesomeIcon.Cog,
            ShowTooltip = () => ImUi.ToolTip(Language.SettingsTitle),
            Click = _ => Windows.OpenPage(Pages.Settings),
        });

        TitleBarButtons.Add(new TitleBarButton {
            AvailableClickthrough = false,
            Icon = FontAwesomeIcon.Heart,
            IconColor = Style.Colors.Red,
            ShowTooltip = () => ImUi.ToolTip("Discord"),
            Click = _ => WindowsApi.OpenUrl("https://discord.gg/BTsHyBzGsN"),
        });

#if DEBUG
        TitleBarButtons.Add(new TitleBarButton {
            AvailableClickthrough = false,
            Icon = FontAwesomeIcon.Bug,
            IconColor = Style.Colors.Green,
            ShowTooltip = () => ImUi.ToolTip("Debug"),
            Click = _ => Windows.Toggle<DebugWindow>(),
        });
#endif
    }
}
