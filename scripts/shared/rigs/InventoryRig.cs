using Godot;
using Godot.Collections;

[GlobalClass, Icon("res://addons/at-icons/node3d/chest.svg")]
public partial class InventoryRig : BaseRig
{
	[ExportCategory("Required Inventory Assembly Components")]
	[Export] public InventoryData InventoryData { get; private set; }
	[Export] public InventoryUi InventoryUi { get; private set; }

	public bool IsOpen { get; private set; } = false;
	public string InventoryName = "Container";
	private Dictionary<ItemData, int> InventoryItems;

	
	public void Init()
	{
		InventoryItems = InventoryData.InvItems.Duplicate();
		
		if (InventoryUi == null)
			return;
		
		InventoryUi.BuildInventoryUi(InventoryName, InventoryItems);
	}

	public void OpenInventory()
	{
		GD.Print("Inventory Opened");
		IsOpen = true;
		InventoryUi.BuildInventoryUi(InventoryName, InventoryItems);
		InventoryUi.ChangeDisplayVisibility(true);
	}
	
	public void CloseInventory()
	{
		GD.Print("Inventory Closed");
		InventoryUi.ChangeDisplayVisibility(false);
		IsOpen = false;
	}
}

// func has_item(item: ItemResource, _qty: int = 1) -> bool:
// 	if _inventory.has(item) and _inventory.get(item) >= _qty:
// 		return true
// 	else:
// 		return false


// func add_item(item: ItemResource, qty: int) -> void:
// 	if get_item_qty(item) > 0:
// 		_inventory.set(item, get_item_qty(item) + qty)
// 	else:
// 		_inventory[item] = qty
	
// func remove_item(item: ItemResource, qty: int) -> void:
// 	if get_item_qty(item) > qty:
// 		_inventory.set(item, get_item_qty(item) - qty)
// 	elif get_item_qty(item) == qty:
// 		_inventory.erase(item)

// func get_item_qty(item: ItemResource) -> int:
// 	if has_item(item):
// 		return _inventory.get(item)
// 	else:
// 		return 0
