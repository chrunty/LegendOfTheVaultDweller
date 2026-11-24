using Godot;

[GlobalClass]
public partial class InventoryUi : Control
{
	[Export] private Label nameLabel;
	[Export] private Label WeightLabel;
	[Export] private VBoxContainer itemSlotContainer;
	[Export] private PackedScene itemUiSlot;

	[Export] private EquipmentUi equipmentUi;


    public override void _Ready()
    {
        this.Visible = false;
    }

	public void RefreshInventoryUi(string containerName, InventoryData data, bool IsPlayer = false)
	{
		foreach (Node slot in itemSlotContainer.GetChildren())
		{
			itemSlotContainer.RemoveChild(slot);
			slot.QueueFree();
		}

		nameLabel.Text = containerName;

		if (itemUiSlot == null)
			return;

		foreach (ItemData item in data.ItemList.Keys)
		{
			InventoryUiItemSlot slot = itemUiSlot.Instantiate<InventoryUiItemSlot>();
			itemSlotContainer.AddChild(slot);
			slot.UpdateDisplay(item, data.ItemList[item]);
		}

		equipmentUi.RefreshEquipmentUi(containerName + "'s Inventory", data);

		if (IsPlayer)
			equipmentUi.Visible = true;
		else
			equipmentUi.Visible = false;
	}

	public void ChangeDisplayVisibility(bool visible) => this.Visible = visible;
}
