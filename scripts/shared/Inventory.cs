using System;
using System.Collections.Generic;

public class Inventory
{
	public float MaxCarryWeight { get; }	// 0 or less = no limit
	public IReadOnlyList<ItemStack> Stacks => stacks;
	public event Action Changed;			// Ui will listen to this
	
	private readonly List<ItemStack> stacks = [];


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

		if (item.HasState())
		{
			for (int i = 0; i < qty; i++)
				stacks.Add(new ItemStack(item, 1));
				item.CreateState();
		}
		else
		{
			foreach (ItemStack stack in stacks)
			{
				if (stack.Item == item)
				{
					stack.Count += qty;
					Changed?.Invoke();
					return;
				}
			}

			stacks.Add(new ItemStack(item, qty));
		}

		Changed?.Invoke();
	}

	public bool Remove(ItemData item, int qty = 1)
	{
		if (item == null || qty <= 0 || Count(item) < qty)
			return false;

		int remaining = qty;
		for (int i = stacks.Count - 1; i >= 0 && remaining > 0; i--)
		{
			ItemStack stack = stacks[i];
			if (stack.Item != item)
				continue;

			if (stack.Count <= remaining)
			{
				remaining -= stack.Count;
				stacks.RemoveAt(i);
			}
			else
			{
				stack.Count -= remaining;
				remaining = 0;
			}
		}

		Changed?.Invoke();
		return true;
	}

	public int Count(ItemData item)
	{
		if (item == null)
			return 0;

		int count = 0;
		foreach (ItemStack stack in stacks)
		{
			if (stack.Item == item)
				count += stack.Count;
		}
		return count;
	}

	public float TotalWeight()
	{
		float weight = 0;
		foreach (ItemStack stack in stacks)
			weight += stack.Count * stack.Item.Weight;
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
