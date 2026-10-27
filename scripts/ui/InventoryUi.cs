using Godot;
using Godot.Collections;

[GlobalClass]
public partial class InventoryUi : Control
{
	[Export] private Label nameLabel;
	[Export] private Label WeightLabel;
	[Export] private GridContainer itemSlotContainer;
	[Export] private Label exitText;


    public override void _Ready()
    {
        this.Visible = false;
    }

	public void BuildInventoryUi(string containerName, Dictionary<ItemData, int> inventoryItems)
	{
		nameLabel.Text = containerName;
	}

	public void ChangeDisplayVisibility(bool visible) => this.Visible = visible;
}
