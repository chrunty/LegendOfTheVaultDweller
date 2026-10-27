using Godot;

[GlobalClass]
public partial class MagazineCog : BaseCog
{
	public AmmoTrait AmmoType { get; private set; }
	private int currentAmmo;
	public int CurrentAmmo 
	{
		get { return currentAmmo; }
		private set { currentAmmo = Mathf.Clamp(value, 0, MaxAmmo); }
	}
	public int MaxAmmo { get; private set; }

	[Signal] public delegate void AmmoChangedEventHandler(int currentAmmo, int maxAmmo);


	public void InitializeAmmo(AmmoTrait ammoType, int maxAmmo, int currentAmmo = 0)
	{
		AmmoType = ammoType;
		MaxAmmo = maxAmmo;
		CurrentAmmo = currentAmmo;
		OnAmmoChanged();
		GD.Print($"{AmmoType}");
		GD.Print($"{CurrentAmmo}/{MaxAmmo}");
	}

	public void SpendAmmo(int qty = 1)
	{
		CurrentAmmo -= qty;
		OnAmmoChanged();
		GD.Print($"{CurrentAmmo}/{MaxAmmo}");
	}

	public void Reload(int qty)
	{
		CurrentAmmo += qty;
		OnAmmoChanged();
		GD.Print($"{CurrentAmmo}/{MaxAmmo}");
	}

	public void SwapAmmo(AmmoTrait ammoType, int qty)
	{
		if (ammoType != null && ammoType != AmmoType)
		{
			AmmoType = ammoType;
			CurrentAmmo = qty;
			OnAmmoChanged();
		}
		GD.Print($"{AmmoType}");
		GD.Print($"{CurrentAmmo}/{MaxAmmo}");
	}

	private void OnAmmoChanged() => EmitSignal(SignalName.AmmoChanged, CurrentAmmo, MaxAmmo);
}
