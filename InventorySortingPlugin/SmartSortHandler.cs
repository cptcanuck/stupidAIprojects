using System.Collections.Generic;
using System.Linq;
using SpaceCraft;
using UnityEngine;

namespace InventorySortingPlugin
{
    /// <summary>
    /// Core logic: given an open container, move items from the player's inventory into it
    /// when those item-group-IDs already exist somewhere in the container.
    /// </summary>
    internal static class SmartSortHandler
    {
        /// <summary>
        /// Performs a smart-sort transfer.
        /// Call this when the player presses the sort key while a container window is open.
        /// </summary>
        /// <param name="playerInventory">The player's current inventory.</param>
        /// <param name="containerInventory">The chest/container inventory that is open.</param>
        internal static void Execute(Inventory playerInventory, Inventory containerInventory)
        {
            if (playerInventory == null || containerInventory == null)
                return;

            // Collect the set of group IDs that are already present in the container.
            HashSet<string> containerGroupIds = GetGroupIds(containerInventory);

            if (containerGroupIds.Count == 0)
            {
                Plugin.Log.LogInfo("SmartSort: container is empty — nothing to match against.");
                return;
            }

            // Gather matching items from the player inventory.
            // Iterate over a snapshot because TransferItem may modify the list.
            List<WorldObject> toMove = playerInventory
                .GetInsideWorldObjects()
                .Where(wo => wo?.GetGroup() != null && containerGroupIds.Contains(wo.GetGroup().GetId()))
                .ToList();

            if (toMove.Count == 0)
            {
                Plugin.Log.LogInfo("SmartSort: no matching items found in player inventory.");
                return;
            }

            Plugin.Log.LogInfo($"SmartSort: moving {toMove.Count} item(s) into container.");

            foreach (WorldObject item in toMove)
            {
                // Stop early if the container is full.
                if (containerInventory.IsFull())
                {
                    Plugin.Log.LogInfo("SmartSort: container is full — stopping early.");
                    break;
                }

                InventoriesHandler.Instance.TransferItem(
                    worldObject:       item,
                    inventoryFrom:     playerInventory,
                    inventoryTo:       containerInventory,
                    callback:          success =>
                    {
                        if (!success)
                            Plugin.Log.LogWarning($"SmartSort: failed to transfer {item.GetGroup().GetId()}");
                    });
            }
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        private static HashSet<string> GetGroupIds(Inventory inventory)
        {
            return inventory
                .GetInsideWorldObjects()
                .Where(wo => wo?.GetGroup() != null)
                .Select(wo => wo.GetGroup().GetId())
                .ToHashSet();
        }
    }
}
