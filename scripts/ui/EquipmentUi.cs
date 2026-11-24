using Godot;
using Godot.Collections;

public partial class EquipmentUi : Control
{
	[Export] private Label nameLabel;
	[Export] private Label WeightLabel;

	[Export] private Label levelLabel;
	[Export] private Label healthLabel;
	[Export] private Label actionPointsLabel;
	[Export] private Label armourClassLabel;

	[Export] private Label strengthLabel;
	[Export] private Label perceptionLabel;
	[Export] private Label enduranceLabel;
	[Export] private Label charismaLabel;
	[Export] private Label intelligenceLabel;
	[Export] private Label agilityLabel;
	[Export] private Label luckLabel;

	[Export] private EquipmentUiItemSlot armourSlot;
	[Export] private EquipmentUiItemSlot beltSLot;
	[Export] private EquipmentUiItemSlot leftHandSlot;
	[Export] private EquipmentUiItemSlot rightHandSlot;


	public void RefreshEquipmentUi(string containerName, InventoryData data)
	{
		nameLabel.Text = containerName;

		float carryMax = data.MaxCarryWeight;
		float currentWeight = data.CalculateTotalWeight();

		WeightLabel.Text = currentWeight + "/" + carryMax;
	}

	private void ClearSlots()
	{
		armourSlot.ClearSlot();
		beltSLot.ClearSlot();
		leftHandSlot.ClearSlot();
		rightHandSlot.ClearSlot();
	}
}
