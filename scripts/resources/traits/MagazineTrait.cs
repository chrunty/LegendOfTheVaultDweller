using Godot;
using Godot.Collections;

[GlobalClass, Icon("res://addons/at-icons/node/tag.svg")]
public partial class MagazineTrait : ItemTrait
{
	[Export] public Array<AmmoTrait> AmmoTypes { get; private set; } = [];
	[Export] public int MaxAmmo { get; private set; } = 30;
	[Export] public float ReloadTime { get; private set; } = 2.0f;

	[Export] public AmmoTrait SelectedAmmoTrait { get; private set; } = null;
	[Export] public int CurrentAmmo { get; private set; } = -1;


	public void InitInstance(AmmoTrait type = null, int qty = -1)
	{
		SetAmmoType(type);
		SetAmmoQty(qty);
	}

	public bool AcceptsAmmo(AmmoTrait ammoType) => AmmoTypes.Contains(ammoType);
	
	public void SetAmmoType(AmmoTrait type)
	{
		if (type == null)
			SelectedAmmoTrait = AmmoTypes[0];
		else
			SelectedAmmoTrait = type;
	}

	public void SetAmmoQty(int qty)
	{
		if (qty == -1)
			CurrentAmmo = MaxAmmo;
		else
			CurrentAmmo = qty;
	}
}
