using Godot;

[GlobalClass]
public partial class InventoryUiItemSlot : PanelContainer
{
	[Export] private TextureRect icon;
	[Export] private Label name;
	[Export] private Label description;
	[Export] private Label qty;
	[Export] private Label weight;
	[Export] private Label value;


	public override void _Ready()
	{
		icon.Texture = null;
		name.Text = "";
		description.Text = "";
		qty.Text = "";
		weight.Text = "";
		value.Text = "";
	}

	public void UpdateDisplay(ItemData item, int qty)
	{
		icon.Texture = item.Icon;
		name.Text = item.DisplayName;
		description.Text = item.Description;
		this.qty.Text = "x "+ qty;
		weight.Text = (int)(item.Weight * qty) + " lbs";
		value.Text = (item.Value * qty) + " caps";
	}
}
