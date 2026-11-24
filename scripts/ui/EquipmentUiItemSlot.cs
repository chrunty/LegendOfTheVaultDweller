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

	public void UpdateDisplay(ItemData item)
	{
		ClearSlot();

		icon.Texture = item.Icon;
		WeaponStatsTrait weapon = item.GetTrait<WeaponStatsTrait>();
		if ( weapon != null)
		{
			firstStatTitle.Text = "Dmg";
			firstStat.Text = weapon.MinDamage + "-" + weapon.MaxDamage;
			secondStatTitle.Text = "Fire Rate";
			secondStat.Text = weapon.AttackSpeed + "/s";

			MagazineTrait magazine = item.GetTrait<MagazineTrait>();
			if (magazine != null)
			{
				thirdStatTitle.Text = "Ammo";
				thirdStat.Text = magazine.CurrentAmmo + "/" + magazine.MaxAmmo;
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
