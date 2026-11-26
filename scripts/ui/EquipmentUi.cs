using Godot;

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
	[Export] private EquipmentUiItemSlot beltSlot;
	[Export] private EquipmentUiItemSlot leftHandSlot;
	[Export] private EquipmentUiItemSlot rightHandSlot;


    public override void _Ready()
    {
        this.Visible = false;
    }
	
	public void Display(CharacterData player, InventoryRig inventory)
	{
		nameLabel.Text = player.Name;
		
		float carryMax = inventory.Contents.MaxCarryWeight;
		float currentWeight = inventory.Contents.TotalWeight();

		WeightLabel.Text = currentWeight + "/" + carryMax; 
	}

	private void ClearSlots()
	{
		armourSlot.ClearSlot();
		beltSlot.ClearSlot();
		leftHandSlot.ClearSlot();
		rightHandSlot.ClearSlot();
	}
}
