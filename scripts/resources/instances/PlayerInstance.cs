using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/floppy_disk.svg")]
public partial class PlayerInstance : Resource, IInstance
{
	[Export] public float CurrentHealth;
	[Export] public InventoryData CurrentInventory;
}
