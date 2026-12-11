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

		EventBus.Instance.HealthUpdated += OnHealthUpdated;
		EventBus.Instance.AmmoUpdated += OnAmmoUpdated;
		EventBus.Instance.MainHandUpdated += OnMainHandUpdated;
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

	private void OnHealthUpdated(float currentHealth, float maxHealth)
	{
		healthLabel.Text = "Health: \n" + currentHealth + "/" + maxHealth;
	}
	
	private void OnAmmoUpdated(float currentAmmo, float maxAmmo)
	{
		ammoLabel.Text = "Ammo: \n" + currentAmmo + "/" + maxAmmo;
	}
	
	private void OnMainHandUpdated(ItemData item)
	{
		itemIcon.Texture = item.Icon;
	}
}
