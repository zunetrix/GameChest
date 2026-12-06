using System;

using Dalamud.Game.Chat;
using Dalamud.Hooking;
using Dalamud.Memory;

using FFXIVClientStructs.FFXIV.Client.UI.Misc;

namespace GameChest;

/// <summary>
/// Detects rolls. /random comes from the game's log messages (<see cref="Dalamud.Plugin.Services.IChatGui.LogMessage"/>),
/// which needs no signature. /dice is not a log message: it still uses a signature hook.
/// </summary>
public unsafe class RollWatcher : IDisposable {
    private readonly Plugin Plugin;

    // LogMessage rows (log kind 74): "/random" -> [name, roll]; "/random N" -> [name, roll, outOf]
    private const uint RandomLogMessageId = 856;
    private const uint RandomWithLimitLogMessageId = 3887;

    private static class Signatures {
        // internal const string DicePrintLog = "48 89 5C 24 ?? 48 89 74 24 ?? 55 57 41 54 41 55 41 56 48 8D 6C 24 ?? 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 45 ?? 0F B7 75"; // 7.4
        internal const string DicePrintLog = "48 89 5C 24 ?? 48 89 6C 24 ?? 56 57 41 56 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 0F B7 BC 24";
    }

    private delegate void DicePrintLogDelegate(RaptureLogModule* module, ushort chatType, byte* userName, void* unused, ushort worldId, ulong accountId, ulong contentId, ushort roll, ushort outOf, uint entityId, byte ident);

    private readonly Hook<DicePrintLogDelegate> DicePrintLogHook;

    public RollWatcher(Plugin plugin) {
        Plugin = plugin;

        DalamudApi.ChatGui.LogMessage += OnLogMessage;

        DicePrintLogHook = DalamudApi.GameInteropProvider.HookFromSignature<DicePrintLogDelegate>(Signatures.DicePrintLog, DicePrintLogDetour);
        DicePrintLogHook.Enable();
    }

    public void Dispose() {
        DalamudApi.ChatGui.LogMessage -= OnLogMessage;
        DicePrintLogHook.Dispose();
    }

    private void OnLogMessage(ILogMessage message) {
        var id = message.LogMessageId;
        if (id != RandomLogMessageId && id != RandomWithLimitLogMessageId)
            return;

        try {
            // the message is only valid during the event: read everything now
            var fullName = GetPlayerFullName(message.SourceEntity);
            if (fullName == null) {
                DalamudApi.PluginLog.Warning($"/random log message {id} without a player source");
                return;
            }

            if (!message.TryGetIntParameter(1, out var roll)) {
                DalamudApi.PluginLog.Warning($"/random log message {id} without a roll parameter");
                return;
            }

            var outOf = 0;
            if (id == RandomWithLimitLogMessageId && !message.TryGetIntParameter(2, out outOf)) {
                DalamudApi.PluginLog.Warning($"/random log message {id} without an out-of parameter");
                return;
            }

            Plugin.RollManager.ProcessIncomingRollMessage(fullName, roll, outOf);
        } catch (Exception ex) {
            DalamudApi.PluginLog.Error(ex, "Unable to process /random roll");
        }
    }

    /// <summary>"Name@World" of a player entity, or null if it is not a player.</summary>
    private static string? GetPlayerFullName(ILogMessageEntity? entity) {
        if (entity is not { IsPlayer: true })
            return null;

        var name = entity.Name.ExtractText();
        var world = entity.HomeWorld.ValueNullable?.Name.ExtractText();
        return string.IsNullOrEmpty(world) ? name : $"{name}@{world}";
    }

    private void DicePrintLogDetour(RaptureLogModule* module, ushort chatType, byte* playerName, void* unused, ushort worldId, ulong accountId, ulong contentId, ushort roll, ushort outOf, uint entityId, byte ident) {
        try {
            var name = MemoryHelper.ReadStringNullTerminated((nint)playerName);
            var world = WorldHelper.GetWorld(worldId);
            var fullName = $"{name}@{world.Value.Name}";

            Plugin.RollManager.ProcessIncomingRollMessage(fullName, roll, outOf);
        } catch (Exception ex) {
            DalamudApi.PluginLog.Error(ex, "Unable to process /dice roll");
        }

        DicePrintLogHook.Original(module, chatType, playerName, unused, worldId, accountId, contentId, roll, outOf, entityId, ident);
    }
}
