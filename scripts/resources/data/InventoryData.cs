using Godot;
using Godot.Collections;

[GlobalClass]
public partial class InventoryData : Resource
{
	[Export] public Dictionary<ItemData, int> InvItems { get; set; } = new Dictionary<ItemData, int>();
}
