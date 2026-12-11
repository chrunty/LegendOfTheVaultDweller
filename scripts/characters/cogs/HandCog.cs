using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/hand.svg")]
public partial class HandCog : Marker3D
{

	[ExportCategory("Required Nodes")]
	[Export] private RayCast3D projectileRayCast;
	[Export] private Marker3D holsterMarker;

	[Export] public ItemData HeldItemData { get; private set; } = null;
	
	private enum HeldItemState 
	{ 
		NoItem, 
		InHand, 
		Holstered, 
		Holstering, 
		Unholstering 
	}
	private HeldItemState state = HeldItemState.NoItem;
	public bool IsItemEquipped => HeldItemData != null;
	public bool IsHoldingItem => state == HeldItemState.InHand;
	public bool IsHolstered => state == HeldItemState.Holstered;
	public bool IsTransitioning => state == HeldItemState.Holstering || state == HeldItemState.Unholstering;

	private Node3D heldItemNode = null;
	private Transform3D initialHeldItemTransform = Transform3D.Identity;
	
	private float elapsedTime = 0.0f;
	private float holsterTime;


	public void Init()
	{
		if (HeldItemData != null)
		{
			InstantiateHeldItem();
			HolsterItem();
		}
	}

	public void PassHolsterTime(float time) => holsterTime = time;

	public override void _PhysicsProcess(double delta)
	{
		if (!IsTransitioning || HeldItemData == null)
			return;
		
		elapsedTime += (float)delta;
		float t = Mathf.Clamp(elapsedTime / holsterTime, 0f, 1f);

		bool holstering = state == HeldItemState.Holstering;
		Transform3D from = (holstering ? this.GlobalTransform : holsterMarker.GlobalTransform) * initialHeldItemTransform;
		Transform3D to = (holstering ? holsterMarker.GlobalTransform : this.GlobalTransform) * initialHeldItemTransform;

		heldItemNode.GlobalTransform = from.InterpolateWith(to, t);

		if (t >= 1.0f)
		{
			if (holstering)
			{
				heldItemNode.Reparent(holsterMarker);
				state = HeldItemState.Holstered;
			}
			else
			{
				state = HeldItemState.InHand;
			}
			heldItemNode.Transform = initialHeldItemTransform;
		}
	}

	public void UseHeldItem(CharacterController characterController)
	{
		if (HeldItemData == null || state != HeldItemState.InHand)
			return;
		
		if (heldItemNode is ITool tool)
			tool.Action();

	}

	public void FireWeapon(CharacterController characterController)
	{
		if (HeldItemData == null || state != HeldItemState.InHand)
			return;
		
		if (heldItemNode is IWeapon weapon)
			weapon.Fire(GetTarget());
	}

	public void ReloadWeapon(CharacterController characterController)
	{
		if (HeldItemData == null || state != HeldItemState.InHand)
			return;
		
		if (heldItemNode is IWeapon weapon)
			weapon.Reload(1);
	}

	public void AimWeapon(CharacterController characterController)
	{
		if (HeldItemData == null || state != HeldItemState.InHand)
			return;
		
		if (heldItemNode is IWeapon weapon)
			weapon.Aim(GetTarget());
	}

	public void HolsterItem()
	{
		if (heldItemNode == null || state != HeldItemState.InHand)
			return;

		elapsedTime = 0.0f;
		state = HeldItemState.Holstering;
	}

	public void UnholsterItem()
	{
		if (heldItemNode == null || state != HeldItemState.Holstered)
			return;
		
		heldItemNode.Reparent(this);
		elapsedTime = 0.0f;
		state = HeldItemState.Unholstering;
	}

	public void SetHeldItem(ItemData itemData)
	{
		if (HeldItemData != itemData)
		{
			ClearHeldItem();
			HeldItemData = itemData;
			InstantiateHeldItem();
		}
	}

	public void ClearHeldItem()
	{
		if (HeldItemData != null)
		{
			heldItemNode?.QueueFree();
			heldItemNode = null;
			HeldItemData = null;
			state = HeldItemState.NoItem;
		}
	}
	
	private void InstantiateHeldItem()
	{
		if (HeldItemData == null || heldItemNode != null)
			return;

		state = HeldItemState.InHand;

		if (HeldItemData.HeldScene != null)
		{
			heldItemNode = HeldItemData.HeldScene.Instantiate() as Node3D;
			
			RangedWeaponRig heldWeapon = heldItemNode as RangedWeaponRig;
			heldWeapon?.InitializeData(HeldItemData, new RangedWeaponInstance());
		}
		else if (HeldItemData.WorldScene != null)
		{
			heldItemNode = HeldItemData.WorldScene.Instantiate() as Node3D;
			heldItemNode.Rotation += new Vector3(Mathf.DegToRad(-90), 0, 0);
			RigidBody3D rigidBody3D = heldItemNode as RigidBody3D;
			rigidBody3D.AddCollisionExceptionWith(GetOwner() as CharacterBody3D);
			rigidBody3D.Freeze = true;
		}

		if (heldItemNode != null)
		{
			AddChild(heldItemNode);
			initialHeldItemTransform = heldItemNode.Transform;
		}
	}

	private Vector3 GetTarget()
	{
		Vector3 target;
		if (projectileRayCast.IsColliding())
			target = projectileRayCast.GetCollisionPoint();
		else
			target = projectileRayCast.GlobalPosition + projectileRayCast.GlobalBasis * projectileRayCast.TargetPosition;
		return target;
	}
}