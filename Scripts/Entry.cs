using BaseLib.Config;
using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using TsukiyukiMiyako.Config;

namespace TsukiyukiMiyako.Scripts;

/// <summary>
/// Mod entry point. The initializer name must match the string passed to ModInitializer.
/// </summary>
[ModInitializer("Init")]
public class Entry
{
    public static void Init()
    {
        // Register the BaseLib config page (模组版本：正式版 / 测试版).
        // Must happen before ModelDb builds the content, so the version is already known
        // when cards/relics register themselves.
        ModConfigRegistry.Register("Tsukiyuki Miyako", MiyakoModConfig.Instance);

        // Apply Harmony patches for game logic modifications
        // Use a unique Harmony ID to avoid conflicts with other mods
        var harmony = new Harmony("sts2.sh1ro.miyako");
        harmony.PatchAll();

        // Register custom Godot scripts so .tscn scenes can resolve C# types
        ScriptManagerBridge.LookupScriptsInAssembly(typeof(Entry).Assembly);
        Log.Info($"[Miyako] Mod initialized! edition={MiyakoModConfig.Edition}");
    }
}
