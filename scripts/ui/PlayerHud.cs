using Godot;

[GlobalClass]
public partial class PlayerHud : Control
{
	[Export] private Label healthLabel;
	[Export] private Label ammoLabel;
	[Export] private TextureRect itemIcon;

	private CharacterData playerData;
	private ItemData weaponData;


    public void Init(CharacterData player, ItemData weapon)
    {
		playerData = player;
		weaponData = weapon;
    }

    public void RefreshHud()
    {
        if (playerData != null && weaponData != null)
		{
			healthLabel.Text = "Health: \n" + 0 + "/" + playerData.MaxHealth;
		}
		if (weaponData != null)
		{
			MagazineTrait magazine = weaponData.GetTrait<MagazineTrait>();
			ammoLabel.Text = "Ammo: \n" + 0 + "/" + magazine.MaxAmmo;

			itemIcon.Texture = weaponData.Icon;
		}
    }
}
