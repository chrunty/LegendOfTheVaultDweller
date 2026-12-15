using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/person_body.svg")]
public partial class CharacterController : CharacterBody3D
{
	#region Export Variables
	[ExportCategory("Required")]
	[Export] public BaseBrain Brain { get; private set; }
	[Export] private CharacterData data;
	[Export] private HealthHitBoxRig health;
	[Export] private HeadRig headRig;
	[Export] private MovementRig movementRig;

	[ExportCategory("Optional")]
	[Export] private HandsRig handsRig;
	[Export] private InventoryRig inventoryRig;
	#endregion

	#region Public Getters
	public CharacterData GetData() => data;
	public InventoryRig GetInventory() => inventoryRig;
	public HealthHitBoxRig GetHealthCog() => health;
	public ItemData GetHeldItem() => handsRig.GetHeldItemData();
	public bool CheckIsAlive() => !health.IsDead;
	#endregion
	
	private bool isFrozen = false;
	private bool isPlayer => Brain is PlayerBrain;


	#region Ready
	public override void _Ready()
	{
		InitiateSystems(this, data);
	}
	#endregion

	public void Revive()
	{
		health.Revive();
	}

	#region Process
	public override void _Process(double delta)
	{
		// Updates the horizontal camera orientation.
		if (Brain != null)
		{
			Brain.UpdateLook(delta);
			Rotation = new Vector3(0f, Brain.Yaw, 0f);
			
			// Updates the HeadRig rotation and positon.
			headRig?.ProcessHead(Brain.Pitch, delta, data.CrouchTransitionSpeed);
		}
	}
	#endregion

	#region Physics Process
	public override void _PhysicsProcess(double delta)
	{
		Brain?.Tick(delta);

		// Update CharacterIntent using the BrainCog.
		CharacterIntent intent = Brain.UpdateIntent(delta);
		// Get current velocity from previous physics tick.
		Vector3 velocity = Velocity;

		// Apply gravity to the player.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
			movementRig?.StopJumpTimer();
		}

		if (CheckIsAlive() && !isFrozen)
		{
			velocity = movementRig.UpdateCharacterSpeed(velocity, intent.MoveDirection, intent.Sprint, (float)delta);
			movementRig?.UpdateMovementAnimation(velocity, (float)delta);

			if (intent.Crouch)
				movementRig?.ToggleCrouch();

			if (IsOnFloor() && intent.Jump)
				movementRig?.StartJump(velocity, data.JumpForce);

			if (intent.Interact)
			{
				handsRig?.TryInteract(this);
				movementRig.Interact();
			}

			if (intent.Inventory)
			{
				EventBus.Instance.EmitSignal(EventBus.SignalName.PlayerOpenedInventory);
			}
			
			if (handsRig != null)
			{
				if (intent.Attack) 
					handsRig.AttackMainHandWeapon();
				if (intent.Reload) 
					handsRig.ReloadMainHandWeapon();
				if (intent.UseOffhand) 
					handsRig.UseOffHandItem();
				if (intent.Holster)
				{
					handsRig.HolsterOrUnholsterMainHandWeapon();
					movementRig?.Aim();
				}
			}
		}
		else
		{
			velocity.X = Velocity.X * data.RagdollMultiplier;
			velocity.Z = Velocity.Z * data.RagdollMultiplier;
		}

		if (intent.CloseUi)
			EventBus.Instance.EmitSignal(EventBus.SignalName.CloseUi);

		Velocity = velocity;
		MoveAndSlide();
	}
	#endregion

	#region Private Methods
	private void InitiateSystems(CharacterController c, CharacterData d)
	{
		// Pass self to BrainCog.
		Brain?.Init(c);
		// Setup HealthCog min and max health.
		health?.SetHealth(d.MaxHealth, d.MaxHealth);
		// Pass self and required data to MovementRig.
		movementRig?.PassDependencies(this, d.MoveSpeed, d.SprintMultiplier, d.CrouchMultiplier, d.Acceleration, d.Deceleration, d.JumpForce);
		movementRig?.Init();

		handsRig?.Init();
		handsRig?.PassData(this, d.HolsterTimeInSeconds);

		inventoryRig?.Init("Inventory");

		if (isPlayer)
		{
			EventBus.Instance.EmitSignal(EventBus.SignalName.ConnectPlayerToSystems, this);
			EventBus.Instance.FreezePlayer += OnFreezePlayer;
			EventBus.Instance.UnfreezePlayer += OnUnfreezePlayer;
		}

		if (isPlayer)
			EventBus.Instance.PlayerShot += health.Damage;
	}
	#endregion

	private void OnFreezePlayer() => isFrozen = true;
	private void OnUnfreezePlayer() => isFrozen = false;
}