using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/person_body.svg")]
public partial class CharacterController : CharacterBody3D
{
	[ExportCategory("Required")]
	[Export] public CharacterData Data { get; private set; }
	[Export] private BrainCog brain;
	[Export] public HealthHitBoxCog Health { get; private set; }
	[Export] private MovementRig movementRig;
	[Export] private HeadRig headRig;

	[ExportCategory("Optional")]
	[Export] private HandsRig handsRig;
	[Export] private InteractorCog interactorCog;
	[Export] private InventoryRig inventoryRig;

	public bool IsAlive => !Health.IsDead;
	public bool Validated => Data != null && brain != null && Health != null && movementRig != null && headRig != null;

	public override void _Ready()
	{
		if (!Validated)
		{
			GD.PushWarning($"{Name} is missing a required part.");
			SetProcess(false);
			SetPhysicsProcess(false);
			return;
		}

		Health.SetHealth(Data.MaxHealth, Data.MaxHealth);
		movementRig.PassDependencies(this, Data.MoveSpeed, Data.SprintMultiplier, Data.CrouchMultiplier, Data.Acceleration, Data.Deceleration);
		movementRig.StanceChanged += headRig.SetEyeHeightOffset;
		handsRig?.PassData(Data.HolsterTimeInSeconds);
		brain.Init(this);
	}

	public override void _Process(double delta)
	{
		brain.UpdateLook(delta);
		Rotation = new Vector3(0f, brain.Yaw, 0f);
		headRig.ProcessHead(brain.Pitch, delta, Data.CrouchTransitionSpeed);
	}

	public override void _PhysicsProcess(double delta)
	{
		// Always ask, even when dead, so the player brain can still read debug/pause keys.
		CharacterIntent intent = brain.UpdateIntent(delta);
		Vector3 velocity = Velocity;

		if (!IsOnFloor())
			velocity += GetGravity() * (float)delta;

		if (IsAlive)
		{
			if (intent.ToggleCrouch)
				movementRig.ToggleCrouch();
			movementRig.UpdateStance();
			velocity = movementRig.ProcessVelocity(velocity, intent.MoveDirection, intent.Sprint, delta);

			if (intent.Jump && IsOnFloor())
				velocity.Y = Data.JumpForce;
			if (intent.Interact)
				interactorCog?.Interact(this);

			if (handsRig != null)
			{
				if (intent.Attack) handsRig.AttackMainHandWeapon();
				if (intent.Aim) handsRig.AimMainHandWeapon();
				if (intent.Reload) handsRig.ReloadMainHandWeapon();
				if (intent.UseOffhand) handsRig.UseOffHandItem();
				if (intent.Holster) handsRig.HolsterOrUnholsterMainHandWeapon();
			}
		}
		else
		{
			velocity.X = Velocity.X * Data.RagdollMultiplier;
			velocity.Z = Velocity.Z * Data.RagdollMultiplier;
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}