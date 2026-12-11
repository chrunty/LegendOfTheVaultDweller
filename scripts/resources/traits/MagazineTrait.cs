using Godot;
using Godot.Collections;

[GlobalClass, Icon("res://addons/at-icons/node/tag.svg")]
public partial class MagazineTrait : ItemTrait
{
	[Export] public Array<AmmoTrait> AmmoTypes { get; private set; } = [];
	[Export] public int MaxAmmo { get; private set; } = 30;
	[Export] public float ReloadTime { get; private set; } = 2.0f;


	public override bool HasState => true;
    public override void InitState(ItemState item)
	{
		item.AmmoInMagazine = 0;
		item.LoadedAmmo = null;
	}

	public bool AcceptsAmmo(ItemData ammoType) => AmmoTypes.Contains(ammoType.GetTrait<AmmoTrait>());
}
