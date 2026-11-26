using Godot;

[GlobalClass]
public partial class InventoryUi : Control
{
	[Export] private Label nameLabel;
	[Export] private Label WeightLabel;
	[Export] private VBoxContainer itemSlotContainer;
	[Export] private PackedScene itemUiSlot;


    public override void _Ready()
    {
        this.Visible = false;
    }

	public void Display(InventoryRig inventory)
	{
		foreach (Node slot in itemSlotContainer.GetChildren())
		{
			itemSlotContainer.RemoveChild(slot);
			slot.QueueFree();
		}

		nameLabel.Text = inventory.InventoryName;

		if (itemUiSlot == null)
			return;

		foreach (ItemData item in inventory.Contents.Items.Keys)
		{
			InventoryUiItemSlot slot = itemUiSlot.Instantiate<InventoryUiItemSlot>();
			itemSlotContainer.AddChild(slot);
			slot.UpdateDisplay(item, inventory.Contents.Items[item]);
		}
	}

	public void ChangeDisplayVisibility(bool visible) => this.Visible = visible;
}
