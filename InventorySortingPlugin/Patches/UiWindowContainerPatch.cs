using HarmonyLib;
using SpaceCraft;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InventorySortingPlugin.Patches
{
    /// <summary>
    /// Patches UiWindowContainer to:
    ///   1. Inject a "Smart Sort" button into the container window UI.
    ///   2. Track the currently-open container so the Update loop knows which
    ///      inventories to work with when the player presses the sort key.
    /// </summary>
    [HarmonyPatch(typeof(UiWindowContainer))]
    internal static class UiWindowContainerPatch
    {
        // Populated while a container window is open; cleared on close.
        internal static Inventory? ActivePlayerInventory;
        internal static Inventory? ActiveContainerInventory;

        // ----------------------------------------------------------------
        // OnOpen — fires when the player opens a container UI
        // ----------------------------------------------------------------

        [HarmonyPostfix]
        [HarmonyPatch(nameof(UiWindowContainer.OnOpen))]
        private static void OnOpen_Postfix(UiWindowContainer __instance)
        {
            // Cache inventories so the keybind handler can reach them.
            ActivePlayerInventory    = __instance.GetPlayerInventory();
            ActiveContainerInventory = __instance.GetSecondInventory();

            // Inject the button if it hasn't been added to this window yet.
            if (__instance.GetComponentInChildren<SmartSortButtonMarker>() != null)
                return;

            InjectSmartSortButton(__instance);
        }

        // ----------------------------------------------------------------
        // OnClose — fires when the player closes a container UI
        // ----------------------------------------------------------------

        [HarmonyPostfix]
        [HarmonyPatch(nameof(UiWindowContainer.OnClose))]
        private static void OnClose_Postfix()
        {
            ActivePlayerInventory    = null;
            ActiveContainerInventory = null;
        }

        // ----------------------------------------------------------------
        // Button injection
        // ----------------------------------------------------------------

        private static void InjectSmartSortButton(UiWindowContainer window)
        {
            // Find the panel that holds the existing action buttons (e.g. "Sort" if the
            // game has one, or the top bar of the container panel).
            // We walk up from any existing Button inside the window to find a suitable parent.
            Button? existingButton = window.GetComponentInChildren<Button>(includeInactive: true);
            if (existingButton == null)
            {
                Plugin.Log.LogWarning("SmartSort: could not find an existing button to anchor next to — button not injected.");
                return;
            }

            Transform buttonParent = existingButton.transform.parent;

            // Clone the existing button so we inherit the same style/size.
            GameObject smartSortGo = Object.Instantiate(existingButton.gameObject, buttonParent);
            smartSortGo.name = "Button_SmartSort";

            // Mark it so we don't inject twice.
            smartSortGo.AddComponent<SmartSortButtonMarker>();

            // Update the label.
            TextMeshProUGUI? label = smartSortGo.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                label.text = $"Smart Sort [{Plugin.SortKey.Value}]";

            // Wire up the click.
            Button btn = smartSortGo.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
                SmartSortHandler.Execute(ActivePlayerInventory!, ActiveContainerInventory!));

            Plugin.Log.LogInfo("SmartSort: injected Smart Sort button into container UI.");
        }
    }

    /// <summary>Marker component so we don't inject the button more than once per window.</summary>
    internal sealed class SmartSortButtonMarker : MonoBehaviour { }
}
