using System;
using System.Collections.Generic;

public class Inventory
{
	public float MaxCarryWeight { get; }	// 0 or less = no limit
	public IReadOnlyDictionary<ItemData, int> Items => items;
	public event Action Changed;			// Ui will listen to this

	private readonly Dictionary<ItemData, int> items = [];
	

	public Inventory(InventoryData definition)
	{
		if(definition == null)
			return;
		
		MaxCarryWeight = definition.MaxCarryWeight;
		foreach (ItemData i in definition.StartingItems.Keys)
		{
			Add(i, definition.StartingItems[i]);
		}
	}

	public void Add(ItemData item, int qty = 1)
	{
		if (item == null || qty <= 0)
			return;

		if (items.ContainsKey(item))
			items[item] += qty;
		else
			items.Add(item, qty);

		Changed?.Invoke();
	}

	public bool Remove(ItemData item, int qty = 1)
	{
		if (item == null || qty <= 0)
			return false;

		if (items.ContainsKey(item) && items[item] >= qty)
		{
			items[item] -= qty;
			if (items[item] == 0)
				items.Remove(item);
			Changed?.Invoke();
			return true;
		}
		return false;
	}

	public int Count(ItemData item)
	{
		if (item == null)
			return 0;

		if (items.TryGetValue(item, out int count))
			return count;
		return 0;
	}

	public float TotalWeight()
	{
		float weight = 0;
		foreach (ItemData item in items.Keys)
			weight += items[item] * item.Weight;
		return weight;
	}

	public bool CanAdd(ItemData item, int qty = 1)
	{
		if (item == null || qty == 0)
			return false;

		if (MaxCarryWeight <= 0)
			return true;

		float target = TotalWeight() + (item.Weight * qty);
		return target <= MaxCarryWeight;
	}
}
