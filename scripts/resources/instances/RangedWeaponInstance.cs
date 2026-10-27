using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/floppy_disk.svg")]
public partial class RangedWeaponInstance : Resource, IInstance
{
	[Export] public int CurrentCondition;
	[Export] public AmmoTrait CurrentLoadedAmmoType;
	[Export] public int CurrentAmmoInChamber;
}
