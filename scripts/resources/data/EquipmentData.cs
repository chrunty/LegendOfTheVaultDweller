using Godot;
using System.Collections;

public partial class EquipmentData : Resource
{
	public ItemData mainHand;	// 0
	public ItemData offHand;	// 1
	public ItemData armour;		// 2
	public ItemData beltSlot;	// 3


	/// <summary>
	/// Updates the characters equipped items.
	/// </summary>
	/// <param name="slot">Range 0-3 (Main, Off, Armour, Belt</param>
	/// <param name="item"></param>
	public void EquipItem(int slot, ItemData item)
	{
		switch (slot)
		{
			case 0:
				mainHand = item;
				break;
			case 1:
				offHand = item;
				break;
			case 2:
				armour = item;
				break;
			case 3:
				beltSlot = item;
				break;
			default:
				break;
		}
	}
}
