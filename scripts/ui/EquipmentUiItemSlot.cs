using Godot;
using System;

public partial class EquipmentUiItemSlot : PanelContainer
{
	[Export] private TextureRect icon;
	[Export] private Label name;
	[Export] private Label firstStatTitle;
	[Export] private Label firstStat;
	[Export] private Label secondStatTitle;
	[Export] private Label secondStat;
	[Export] private Label thirdStatTitle;
	[Export] private Label thirdStat;

	
	public override void _Ready()
	{
		ClearSlot();
	}

	public void UpdateDisplay(ItemStack stack)
	{
		ClearSlot();

		if (stack == null)
			return;

		icon.Texture = stack.Item.Icon;
		WeaponStatsTrait weapon = stack.Item.GetTrait<WeaponStatsTrait>();
		if ( weapon != null)
		{
			firstStatTitle.Text = "Dmg";
			firstStat.Text = weapon.MinDamage + "-" + weapon.MaxDamage;
			secondStatTitle.Text = "Fire Rate";
			secondStat.Text = weapon.AttackSpeed + "/s";

			MagazineTrait magazine = stack.Item.GetTrait<MagazineTrait>();
			if (magazine != null)
			{
				thirdStatTitle.Text = "Ammo";
				thirdStat.Text = stack.State?.AmmoInMagazine.ToString();
			}
		}
	}

	public void ClearSlot()
	{
		icon.Texture = null;
		name.Text = "";
		firstStatTitle.Text = "";
		firstStat.Text = "";
		secondStatTitle.Text = "";
		secondStat.Text = "";
		thirdStatTitle.Text = "";
		thirdStat.Text = "";
	}
}
