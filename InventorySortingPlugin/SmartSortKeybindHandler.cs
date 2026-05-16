using InventorySortingPlugin.Patches;
using UnityEngine;

namespace InventorySortingPlugin
{
    /// <summary>
    /// MonoBehaviour that runs every frame while the plugin is loaded.
    /// Fires the smart-sort action when the configured key is pressed and a
    /// container window is currently open.
    /// </summary>
    internal sealed class SmartSortKeybindHandler : MonoBehaviour
    {
        private void Update()
        {
            if (!Input.GetKeyDown(Plugin.SortKey.Value))
                return;

            if (UiWindowContainerPatch.ActivePlayerInventory == null ||
                UiWindowContainerPatch.ActiveContainerInventory == null)
                return;

            SmartSortHandler.Execute(
                UiWindowContainerPatch.ActivePlayerInventory,
                UiWindowContainerPatch.ActiveContainerInventory);
        }
    }
}
