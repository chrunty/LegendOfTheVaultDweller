using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/voxels.svg")]
public partial class HandsRig : BaseRig
{
	[ExportCategory("Main Cogs")]
	[Export] private HandCog mainHandCog;
	[Export] private HandCog offhandCog;
	[Export] private InteractorCog interactorCog;

	[ExportCategory("Holster Markers")]
	[Export] private Marker3D mainHolsterMarker;
	[Export] private Marker3D offHolsterMarker;
	[Export] private Marker3D backHolsterMarker;

	public bool HandsChecked => mainHandCog != null && offhandCog != null;
	public bool HolstersChecked => mainHolsterMarker != null && offHolsterMarker != null && backHolsterMarker != null;
	public bool Validated => HandsChecked && HolstersChecked;


	private CharacterController owner = null;

	private void PrintMissingDependencies()
	{
        if (!HandsChecked)
			GD.Print($"{this.Name} missing a HandCog.");
		if (!HolstersChecked)
			GD.Print($"{this.Name} missing a Holster Marker.");
	}

    public void Init()
    {
        PrintMissingDependencies();

		mainHandCog?.Init();
		offhandCog?.Init();
    }
	
	public T GetHeldItemData<T>(bool mainHand) where T : ItemData
	{
		if (mainHand)
			return (T)mainHandCog.HeldItemData;
		return (T)offhandCog.HeldItemData;
	}

	public void PassData(CharacterController owner, float holsterTime)
	{
		this.owner = owner;
		mainHandCog.PassHolsterTime(holsterTime);
		offhandCog.PassHolsterTime(holsterTime);
	}

	public void TryInteract(CharacterController character)
	{
		interactorCog.Interact(character);
	}

	// TODO: Finish building the items / weapons system.
	public void AttackMainHandWeapon()
	{
		if (mainHandCog == null || !mainHandCog.IsHoldingItem || mainHandCog.IsTransitioning)
			return;
		
		mainHandCog.FireWeapon(owner);
	}
	public void ReloadMainHandWeapon()
	{
		if (mainHandCog == null || !mainHandCog.IsHoldingItem || mainHandCog.IsTransitioning)
			return;

		mainHandCog.ReloadWeapon(owner);
	}

	public void AimMainHandWeapon()
	{
		if (mainHandCog == null || !mainHandCog.IsHoldingItem || mainHandCog.IsTransitioning)
			return;

		mainHandCog.AimWeapon(owner);
	}

	public void UseOffHandItem()
	{
		if (offhandCog == null || !offhandCog.IsHoldingItem || offhandCog.IsTransitioning)
			return;

		GD.Print("Using offhand item.");
		offhandCog.UseHeldItem(owner);
	}

	public void HolsterOrUnholsterMainHandWeapon()
	{	
		if (mainHandCog == null || mainHandCog.IsTransitioning)
			return;
		
		if (mainHandCog.IsHolstered)
			mainHandCog.UnholsterItem();
		else
			mainHandCog.HolsterItem();
	}

	public void HolsterOrUnholsterOffHandWeapon()
	{
		if (offhandCog == null || offhandCog.IsTransitioning)
			return;
		
		if (offhandCog.IsHolstered)
			offhandCog.UnholsterItem();
		else
			offhandCog.HolsterItem();
	}

	private void HolsterMainHandWeapon()
	{
		if (mainHandCog == null || mainHandCog.IsTransitioning)
			return;
		
		mainHandCog.HolsterItem();
	}

	private void UnholsterMainHandWeapon()
	{
		if (mainHandCog == null || mainHandCog.IsTransitioning)
			return;
		
		mainHandCog.UnholsterItem();
	}

	private void HolsterOffHandWeapon()
	{
		if (offhandCog == null || offhandCog.IsTransitioning)
			return;
		
		offhandCog.HolsterItem();
	}
	
	private void UnholsterOffHandWeapon()
	{
		if (offhandCog == null || offhandCog.IsTransitioning)
			return;
		
		offhandCog.UnholsterItem();
	}
}