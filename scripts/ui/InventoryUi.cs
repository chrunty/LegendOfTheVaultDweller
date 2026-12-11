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

		foreach (ItemStack stack in inventory.Contents.Stacks)
		{
			InventoryUiItemSlot slot = itemUiSlot.Instantiate<InventoryUiItemSlot>();
			itemSlotContainer.AddChild(slot);
			slot.UpdateDisplay(stack.Item, stack.Count);
		}
	}

	public void ChangeDisplayVisibility(bool visible) => this.Visible = visible;
}
