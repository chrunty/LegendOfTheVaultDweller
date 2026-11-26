using Godot;
using Godot.Collections;

[GlobalClass]
public partial class InventoryData : Resource
{
	[Export] public float MaxCarryWeight { get; private set; } = 0f;	// 0 means no limit.
	[Export] public Dictionary<ItemData, int> StartingItems { get; private set; } = [];
}
