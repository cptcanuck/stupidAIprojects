# Inventory Sorting Plugin for Planet Crafter

Press a configurable key (**default: `V`**) while a chest/container window is open to perform a **Smart Sort**: all items in your inventory that match a resource type *already present* in the chest are automatically moved into it.

## Examples

| Chest contains | What gets moved from your inventory |
|---|---|
| Iron × 3 | All your Iron |
| Titanium × 1, Silicon × 5 | All your Titanium **and** all your Silicon |
| (empty chest) | Nothing — empty chests are skipped |

The sort respects the chest's capacity and stops when it is full.

## Installation

1. Install [BepInEx for Planet Crafter](https://thunderstore.io/c/planet-crafter/p/BepInEx/BepInExPack_Planet_Crafter/).
2. Drop `InventorySortingPlugin.dll` into `BepInEx/plugins/`.
3. Launch the game.

## Configuration

Edit `BepInEx/config/com.cptcanuck.planetcrafter.inventorysorting.cfg` (created on first run):

```ini
[Controls]
# Which key triggers the smart sort while a container is open.
SmartSortKey = V
```

Any `KeyCode` value is accepted (e.g. `F`, `G`, `Alpha1`).

## How it works

- Hooks into `UiWindowContainer.OnOpen` / `OnClose` to track the active inventories.
- Injects a **Smart Sort [V]** button into the container UI (same style as existing buttons).
- Also fires on keypress so you can sort without reaching for the mouse.
- Uses the game's own `InventoriesHandler.TransferItem` so all server/client sync happens correctly in multiplayer.
