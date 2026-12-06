using System;
using System.Linq;
using System.Numerics;

using Dalamud.Bindings.ImGui;
using Dalamud.Game.Text;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;

using GameChest.Resources;

namespace GameChest;

public class SettingsWidget : Widget {
    private Plugin Plugin { get; }
    private string _customCommandInput = string.Empty;
    private XivChatType _bulkOutputChannel = XivChatType.Say;
    private readonly ThemeEditor _themeEditor;

    public SettingsWidget(Plugin plugin) {
        Plugin = plugin;
        _themeEditor = new ThemeEditor(plugin.Config, plugin.Config.Save);
    }

    public override void OnShow() {
        _customCommandInput = Plugin.Config.CustomCommand;
    }

    public override void Draw() {
        DrawGeneralSection();
        ImGui.Spacing();
        ImGui.Spacing();
        DrawOutputChannelSection();
        ImGui.Spacing();
        ImGui.Spacing();
        DrawPhraseDelaySection();
        ImGui.Spacing();
        ImGui.Spacing();
        DrawWindowSection();
        ImGui.Spacing();
        ImGui.Spacing();
        DrawAppearanceSection();
        ImGui.Spacing();
        ImGui.Spacing();
        DrawDeveloperSection();
        ImGui.Spacing();
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Spacing();
        DrawActionButtons();
    }

    private void DrawGeneralSection() {
        using (ImUi.GroupPanel(Language.SettingsGeneralTab)) {
            var listenToRollMessages = Plugin.Config.ListenToRollMessages;
            if (ImGui.Checkbox("Listen to roll messages##ListenToRollMessages", ref listenToRollMessages)) {
                Plugin.Config.ListenToRollMessages = listenToRollMessages;
                Plugin.Config.Save();
            }

            ImGui.Spacing();

            var listenToChatMessages = Plugin.Config.ListenToChatMessages;
            if (ImGui.Checkbox("Listen to chat messages##ListenToChatMessages", ref listenToChatMessages)) {
                Plugin.Config.ListenToChatMessages = listenToChatMessages;
                Plugin.Config.Save();
            }

            if (ImGui.CollapsingHeader("Allowed Chats")) {
                ImGui.Indent();
                if (ImGui.BeginCombo("##ListenedChatTypesSelectList", "Select Chat to Listen")) {
                    foreach (var chatType in Plugin.ChatWatcher.AllowedChatTypes.Except(Plugin.Config.ListenedChatTypes)) {
                        if (ImGui.Selectable($"{chatType}", false)) {
                            Plugin.Config.ListenedChatTypes.Add(chatType);
                            Plugin.Config.Save();
                        }
                    }
                    ImGui.EndCombo();
                }

                ImGui.Spacing();
                ImGui.Text("Listened Chats");
                if (ImGui.BeginListBox("##ListenedChatTypes", new Vector2(-1, 100))) {
                    foreach (var chatType in Plugin.Config.ListenedChatTypes.ToList()) {
                        if (ImGui.Selectable($"{chatType}", false) && ImGui.GetIO().KeyCtrl) {
                            Plugin.Config.ListenedChatTypes.Remove(chatType);
                            Plugin.Config.Save();
                        }
                        ImUi.ToolTip(Language.ConfirmationInstructionTooltip);
                    }
                    ImGui.EndListBox();
                }
                ImGui.Unindent();
            }

            ImGui.Spacing();

            ImGui.Text("Highlight Color");
            ImGui.SetNextItemWidth(250);
            Plugin.Config.HighlightColor = ImGuiComponents.ColorPickerWithPalette(1, "##MacroColorInput", Plugin.Config.HighlightColor);
            ImGui.SameLine();
            if (ImUi.IconButton(FontAwesomeIcon.Undo, "##ResetHighlightColorBtn", "Reset")) {
                Plugin.Config.HighlightColor = Configuration.DefaultHighlightColor;
            }

            ImGui.Spacing();

            ImGui.Text("Custom Command");
            ImUi.ToolTip("Optional alias command (e.g. /fclub).");
            ImGui.SetNextItemWidth(150 * ImGuiHelpers.GlobalScale);
            ImGui.InputTextWithHint("##CustomCommand", "/fclub", ref _customCommandInput, 32);
            ImGui.SameLine();
            if (ImGui.Button("Apply##ApplyCustomCommand")) {
                if (string.IsNullOrWhiteSpace(_customCommandInput))
                    Plugin.PluginCommandManager.ClearCustomCommand();
                else
                    Plugin.PluginCommandManager.SetCustomCommand(_customCommandInput);
                _customCommandInput = Plugin.Config.CustomCommand;
            }
        }
    }

    private void DrawOutputChannelSection() {
        using (ImUi.GroupPanel("Output Channel")) {
            ImGui.TextDisabled("Set output channel for all games at once.");
            ImGui.Spacing();
            OutputChannelCombo.Draw("##BulkOutputChannel", ref _bulkOutputChannel, 180f * ImGuiHelpers.GlobalScale);
            ImGui.SameLine();
            if (ImGui.Button("Apply to all##ApplyBulkChannel")) {
                Plugin.GameManager.SetAllOutputChannels(_bulkOutputChannel);
                Plugin.Config.Save();
            }
        }
    }

    private void DrawPhraseDelaySection() {
        using (ImUi.GroupPanel("Phrase Delay")) {
            var enabled = Plugin.Config.PhraseDelayEnabled;
            if (ImGui.Checkbox("Enable random delay##PhraseDelayEnabled", ref enabled)) {
                Plugin.Config.PhraseDelayEnabled = enabled;
                Plugin.Config.Save();
            }
            ImUi.HelpMarker("Adds a random delay before sending each phrase, making announcements feel more natural.");

            using (ImRaii.Disabled(!Plugin.Config.PhraseDelayEnabled)) {
                ImGui.Spacing();

                var minMs = Plugin.Config.PhraseDelayMinMs;
                ImGui.SetNextItemWidth(150 * ImGuiHelpers.GlobalScale);
                if (ImGui.InputInt("Min (ms)##PhraseDelayMin", ref minMs, 1, 1)) {
                    Plugin.Config.PhraseDelayMinMs = Math.Clamp(minMs, 0, Plugin.Config.PhraseDelayMaxMs);
                    Plugin.Config.Save();
                }

                var maxMs = Plugin.Config.PhraseDelayMaxMs;
                ImGui.SetNextItemWidth(150 * ImGuiHelpers.GlobalScale);
                if (ImGui.InputInt("Max (ms)##PhraseDelayMax", ref maxMs, 1, 1)) {
                    Plugin.Config.PhraseDelayMaxMs = Math.Clamp(maxMs, Plugin.Config.PhraseDelayMinMs, 10000);
                    Plugin.Config.Save();
                }

                using (ImRaii.PushColor(ImGuiCol.Text, Style.Colors.Gray)) {
                    var minS = Plugin.Config.PhraseDelayMinMs / 1000f;
                    var maxS = Plugin.Config.PhraseDelayMaxMs / 1000f;
                    ImGui.Text($"{minS:0.0}s - {maxS:0.0}s");
                }
            }
        }
    }

    private void DrawWindowSection() {
        using (ImUi.GroupPanel("Window")) {
            var openOnStartup = Plugin.Config.OpenOnStartup;
            if (ImGui.Checkbox(Language.SettingsWindowOpenOnStartup, ref openOnStartup)) {
                Plugin.Config.OpenOnStartup = openOnStartup;
                Plugin.Config.Save();
            }

            var openOnLogin = Plugin.Config.OpenOnLogin;
            if (ImGui.Checkbox(Language.SettingsWindowOpenLogin, ref openOnLogin)) {
                Plugin.Config.OpenOnLogin = openOnLogin;
                Plugin.Config.Save();
            }

            var allowCloseWithEscape = Plugin.Config.AllowCloseWithEscape;
            if (ImGui.Checkbox(Language.SettingsWindowAllowCloseWithEscape, ref allowCloseWithEscape)) {
                Plugin.Config.AllowCloseWithEscape = allowCloseWithEscape;
                Plugin.Config.Save();
                Plugin.Ui.MainWindow.UpdateWindowConfig();
            }
        }
    }

    private void DrawAppearanceSection() {
        using (ImUi.GroupPanel("Appearance")) {
            _themeEditor.DrawSelector();
            if (ImGui.CollapsingHeader("Theme Editor##GcThemeEditor"))
                _themeEditor.DrawEditor();
        }
    }

    private void DrawDeveloperSection() {
        using (ImUi.GroupPanel("Developer")) {
            var debugMode = Plugin.Config.DebugMode;
            if (ImGui.Checkbox("Debug Mode##DebugMode", ref debugMode)) {
                Plugin.Config.DebugMode = debugMode;
                Plugin.Config.Save();
            }
            ImUi.HelpMarker("""
            Enables the Simulate Roll button on all game windows.
            Useful for solo testing and learning the games.
            """);
        }
    }

    private void DrawActionButtons() {
        using (ImRaii.PushColor(ImGuiCol.Button, Style.Components.ButtonPurpleNormal)
            .Push(ImGuiCol.ButtonHovered, Style.Components.ButtonPurpleHovered)
            .Push(ImGuiCol.ButtonActive, Style.Components.ButtonPurpleActive)) {
            if (ImGui.Button(Language.OpenPluginFolder))
                WindowsApi.OpenFolder(DalamudApi.PluginInterface.ConfigDirectory.FullName);

            ImGui.SameLine();
            ImGuiHelpers.ScaledDummy(0, 20);
            ImGui.SameLine();

            if (ImGui.Button(Language.OpenPluginConfigFile))
                WindowsApi.OpenFile(DalamudApi.PluginInterface.ConfigFile.FullName);
        }
    }
}
