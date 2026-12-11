using Godot;

public partial class RangedWeaponRig : BaseRig, IWeapon
{
	[Export] private AnimationCog animationCog;
	[Export] private MuzzleCog muzzleCog;
	[Export] private MagazineCog ammoCog;

	private ItemData data;
	private RangedWeaponInstance saveData;

	private ConditionTrait conditionTrait;
	private WeaponStatsTrait weaponStatsTrait;
	private MagazineTrait magazineTrait;

	private bool cogsChecked => animationCog != null && muzzleCog != null && ammoCog != null;
	public bool Validated => cogsChecked;


	public void InitializeData(ItemData data, RangedWeaponInstance saveData)
	{
		this.data = data;
		saveData ??= this.saveData = saveData;

		conditionTrait = data.GetTrait<ConditionTrait>();
		weaponStatsTrait = data.GetTrait<WeaponStatsTrait>();
		magazineTrait = data.GetTrait<MagazineTrait>();
		
		saveData ??= new()
		{
			CurrentCondition = (int)conditionTrait.MaxCondition,
			CurrentLoadedAmmoType = magazineTrait.AmmoTypes[0],
			CurrentAmmoInChamber = magazineTrait.MaxAmmo
		};

		ammoCog.InitializeAmmo(magazineTrait.AmmoTypes[0], magazineTrait.MaxAmmo, 0);
		EventBus.Instance.EmitSignal(EventBus.SignalName.AmmoUpdated, ammoCog.CurrentAmmo, ammoCog.MaxAmmo);
	}
	public void Fire(Vector3 target)
	{
		if (animationCog.IsAnimationPlaying)
			return;
		
		if (ammoCog.CurrentAmmo > 0)
		{
			ammoCog.SpendAmmo(1);
			animationCog.PlayAnimation("fire");
			muzzleCog.FireProjectile(ammoCog.AmmoType, target, weaponStatsTrait.CalculateDamage());
			GD.Print("Firing main hand weapon.");
		}
		else
		{
			animationCog.PlayAnimation("no_ammo");
		}
		EventBus.Instance.EmitSignal(EventBus.SignalName.AmmoUpdated, ammoCog.CurrentAmmo, ammoCog.MaxAmmo);
	}

	public void Reload(int qty)
	{
		if (animationCog.IsAnimationPlaying)
			return;
		
		if (ammoCog.CurrentAmmo < magazineTrait.MaxAmmo)
		{
			animationCog.PlayAnimation("reload");
			ammoCog.Reload(magazineTrait.MaxAmmo - ammoCog.CurrentAmmo);
			GD.Print("Reloading main hand weapon.");
		}
		EventBus.Instance.EmitSignal(EventBus.SignalName.AmmoUpdated, ammoCog.CurrentAmmo, ammoCog.MaxAmmo);
	}

	public void Aim(Vector3 target)
	{
		if (animationCog.IsAnimationPlaying)
			return;
		
		GD.Print("Aiming main hand weapon.");
	}
}
