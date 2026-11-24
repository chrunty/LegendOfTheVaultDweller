using Godot;
using Godot.Collections;

[GlobalClass]
public partial class InventoryData : Resource
{
	[Export] public float MaxCarryWeight { get; private set; } = 100f;
	[Export] public Dictionary<ItemData, int> DefaultItemList { get; private set; } = [];
	
	public Dictionary<ItemData, int> ItemList { get; private set; } = [];


	public void InitInstance()
	{
		ItemList = DefaultItemList.Duplicate(true);
	}

	#region Actions
	public void AddItem(ItemData item, int qty = 1) => ItemList.Add(item, qty);
	
	public void RemoveItem(ItemData item, int qty = 1)
	{
		if (ContainsItem(item, qty))
		{
			ItemList[item] -= qty;
			if (ItemList[item] == 0)
				ItemList.Remove(item);
		}
	}
	#endregion

	#region Checks
	public float CalculateTotalWeight()
	{
		float weight = 0;
		foreach (ItemData item in ItemList.Keys)
			weight += ItemList[item] * item.Weight;
		return weight;
	}

	public bool CanAddItem(ItemData item, int qty = 1)
	{
		float target = CalculateTotalWeight() + (item.Weight * qty);
		if (target <= MaxCarryWeight)
			return true;
		else
			return false;
	}

	public bool ContainsItem(ItemData item, int qty = 1) => ItemList.ContainsKey(item) && ItemList[item] >= qty;
	public int GetItemCount(ItemData item) => ItemList[item];
	#endregion
}
