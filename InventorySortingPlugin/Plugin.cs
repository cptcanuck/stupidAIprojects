using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace InventorySortingPlugin
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log = null!;

        // Configurable keybind — players can change this in BepInEx/config/
        internal static ConfigEntry<KeyCode> SortKey = null!;

        private Harmony _harmony = null!;

        private void Awake()
        {
            Log = Logger;

            SortKey = Config.Bind(
                section: "Controls",
                key: "SmartSortKey",
                defaultValue: KeyCode.V,
                description: "Press this key while a chest/container is open to move matching items from your inventory into it.");

            _harmony = new Harmony(PluginInfo.PLUGIN_GUID);
            _harmony.PatchAll();

            // Attach the per-frame keybind listener to this plugin object.
            gameObject.AddComponent<SmartSortKeybindHandler>();

            Log.LogInfo($"{PluginInfo.PLUGIN_NAME} v{PluginInfo.PLUGIN_VERSION} loaded. Smart-sort key: {SortKey.Value}");
        }

        private void OnDestroy()
        {
            _harmony.UnpatchSelf();
        }
    }
}
