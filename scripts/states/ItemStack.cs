using System;

public class ItemStack
{
	public ItemData Item { get; }
	public int Count { get; internal set; }
	public ItemState State { get; }


	public ItemStack(ItemData item, int count, ItemState state = null)
	{
        ArgumentNullException.ThrowIfNull(item);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        Item = item;
		Count = count;
		State = state;
	}
}
