using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/chest.svg")]
public partial class InventoryRig : BaseRig
{
	[ExportCategory("Required Inventory Assembly Components")]
	[Export] public InventoryData InventoryData { get; private set; }
	[Export] public InventoryUi InventoryUi { get; private set; }

	public bool IsOpen { get; private set; } = false;
	public string InventoryName = "Container";

	
	public void Init(string name)
	{
		InventoryData.InitInstance();
		
		if (InventoryUi == null)
			return;

		if (name != "")
			InventoryName = name;
		
		InventoryUi.RefreshInventoryUi("Inventory", InventoryData);
	}

	public void OpenInventory(bool isPlayer = false)
	{
		IsOpen = true;
		InventoryUi.RefreshInventoryUi(InventoryName, InventoryData, isPlayer);
		InventoryUi.ChangeDisplayVisibility(true);

		UiLayerHelper.SetLayersVisibleForEquipmentUi(Owner, (1 << 0) | (1 << 1));
	}
	
	public void CloseInventory()
	{
		InventoryUi.ChangeDisplayVisibility(false);
		IsOpen = false;

		UiLayerHelper.SetLayersVisibleForEquipmentUi(Owner, 1 << 0);
	}
}
