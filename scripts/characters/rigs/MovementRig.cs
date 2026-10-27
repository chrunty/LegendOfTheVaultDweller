using Godot;

// FIXME: Crouching: my mesh adjustments work but not my collision shape adjustments.
[GlobalClass, Icon("res://addons/at-icons/node3d/arrow_cross.svg")]
public partial class MovementRig : BaseRig
{
	// How far the body's height moved from standing: 0 when standing, negative when crouched.
	[Signal] public delegate void StanceChangedEventHandler(float heightOffset);

	[ExportCategory("Required Movement Nodes")]
	[Export] private CsgCylinder3D playerMesh = null;
	[Export] private CollisionShape3D collisionShape = null;
	[Export] private CollisionShape3D hitBoxCollisionShape = null;

	public bool Validated => playerMesh != null && collisionShape != null && hitBoxCollisionShape != null;

	private float StandingHeight = 2.0f;
	private float CrouchingHeight = 1.5f;

	private CharacterBody3D characterBody;

	private float moveSpeed;
	private float sprintMultiplier;
	private float crouchMultiplier;
	private float acceleration;
	private float deceleration;

	private bool wantsToCrouch = false;
	public bool IsCrouching { get; private set; } = false;
	public void ToggleCrouch() => wantsToCrouch = !wantsToCrouch;


	public override void _Ready()
	{
        PrintMissingDependencies();
        StandingHeight = playerMesh.Height;
		CrouchingHeight = StandingHeight * 0.75f;
	}

	public void PrintMissingDependencies()
	{
		if (playerMesh == null)
			GD.Print($"{Name} missing the player mesh.");
		if (collisionShape == null)
			GD.Print($"{Name} missing a collision shape.");
		if (hitBoxCollisionShape == null)
			GD.Print($"{Name} missing the hitbox collision shape.");
	}

	public void PassDependencies(CharacterBody3D characterBody, float moveSpeed, float sprintMultiplier, float crouchMultiplier, float acceleration, float deceleration)
	{
		this.characterBody = characterBody;
		this.moveSpeed = moveSpeed;
		this.sprintMultiplier = sprintMultiplier;
		this.crouchMultiplier = crouchMultiplier;
		this.acceleration = acceleration;
		this.deceleration = deceleration;
	}

	public void UpdateStance()
	{
		if (wantsToCrouch == IsCrouching)
			return;
		if (!wantsToCrouch && !IsAbleToStand())
			return;

		IsCrouching = wantsToCrouch;
		float height = IsCrouching ? CrouchingHeight : StandingHeight;
		ApplyStanceHeight(height);
		EmitSignal(SignalName.StanceChanged, height - StandingHeight);
	}

	private void ApplyStanceHeight(float height)
	{
		// HACK: Resizes the placeholder mesh until there's a real character model.
		playerMesh.Height = height;
		playerMesh.Position = new Vector3(0f, height / 2f, 0f);

		SetShapeHeight(collisionShape, height);
		SetShapeHeight(hitBoxCollisionShape, height);
	}

	private static void SetShapeHeight(CollisionShape3D shapeNode, float height)
	{
		switch (shapeNode.Shape)
		{
			case CapsuleShape3D capsule:
				capsule.Height = height;
				break;
			case CylinderShape3D cylinder:
				cylinder.Height = height;
				break;
			default:
				GD.PushWarning($"{shapeNode.Name} has a {shapeNode.Shape?.GetType().Name ?? "missing"} shape, which has no height to change.");
				return;
		}
		shapeNode.Position = new Vector3(0f, height / 2f, 0f);
	}

	private bool IsAbleToStand()
	{
		Vector3 motion = Vector3.Up * (StandingHeight - CrouchingHeight);
		return !characterBody.TestMove(characterBody.GlobalTransform, motion);
	}

	public Vector3 ProcessVelocity(Vector3 velocity, Vector3 wishDirection, bool wantsToSprint, double delta)
	{
		float speed = moveSpeed;
		if (wantsToSprint)
			speed *= sprintMultiplier;
		if (IsCrouching)
			speed *= crouchMultiplier;

		Vector3 horizontal = new Vector3(velocity.X, 0f, velocity.Z);
		Vector3 targetHorizontal = wishDirection * speed;
		float rate = wishDirection.IsZeroApprox() ? deceleration : acceleration;
		horizontal = horizontal.MoveToward(targetHorizontal, rate * (float)delta);

		return new Vector3(horizontal.X, velocity.Y, horizontal.Z);
	}
}