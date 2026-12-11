using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/arrow_cross.svg")]
public partial class MovementRig : BaseRig
{
	#region Enums
	private enum CurrentAnimationState { Idle, Walking, Jumping }
	#endregion

	#region AnimationTree Paths
	private static readonly StringName MoveStandBlendParam = "parameters/Locomotion/Ground/MoveStand/blend_amount";
	private static readonly StringName MoveCrouchBlendParam = "parameters/Locomotion/Ground/MoveCrouch/blend_amount";
	private static readonly StringName MoveStandSpeedParam = "parameters/Locomotion/Ground/MoveStandSpeed/scale";
	private static readonly StringName MoveCrouchSpeedParam = "parameters/Locomotion/Ground/MoveCrouchSpeed/scale";

	private static readonly StringName StanceParam = "parameters/Locomotion/Ground/Stance/transition_request";
	private static readonly StringName AirBlendParam = "parameters/Locomotion/Air/blend_position";

	private static readonly StringName PlaybackParam = "parameters/Locomotion/playback";
	private static readonly StringName JumpStartState = "JumpStart";
	#endregion

	#region Export Vars
	[ExportCategory("Required Movement Nodes")]
	[Export] private CollisionShape3D collisionShape = null;
	[Export] private AnimationTree playerAnimationTree = null;
	[Export] private Marker3D heightMarker = null;
	[Export] private RayCast3D standUpCast = null;

	[ExportGroup("Animation Settings")]
	[Export] private float animationBlendSpeed = 15f;

	[ExportGroup("Jump Settings")]
	[Export(PropertyHint.Range, "0.02, 0.5, 0.01")] private float jumpWindup = 0.1f; 

	[ExportGroup("Aim Settings")]
	[Export] private float aimSpeed = 4.75f;
	[Export] private LookAtModifier3D clavicle, upperarm, lowerarm, hand;
	#endregion

	#region Animation Vars
	private AnimationNodeStateMachinePlayback playback;
	private float walkVal = 0f;
	#endregion

	private CharacterBody3D characterBody;
	private CapsuleShape3D capsuleShape;

	#region Character Data
	private float moveSpeed, sprintMultiplier, crouchMultiplier, acceleration, deceleration, jumpForce;
	#endregion

	#region Walk Vars
	const float slideDistance = 0.9f;
	const float slideFrames = 16f;
	const float blenderFps = 24f;
	private float animWalkSpeed = slideDistance / (slideFrames / blenderFps);
	#endregion

	#region Crouch Vars
	private bool isCrouching = false;
	#endregion

	#region Jump Vars
	private Timer jumpTimer = new();
	#endregion

	#region Aim Vars
	private float clavicleInfluence, upperarmInfluence, lowerarmInfluence, handInfluence;
	private bool isAiming = false;
	#endregion


	#region Initialization
	public void Init()
	{
		capsuleShape = collisionShape.Shape as CapsuleShape3D;

		if (playerAnimationTree != null)
		{
			playerAnimationTree.Active = true;
			playback = playerAnimationTree.Get(PlaybackParam).As<AnimationNodeStateMachinePlayback>();
		}

		BuildJumpTimer();
		SetupAimBones();
	}

	public void PassDependencies(CharacterBody3D characterBody, float moveSpeed, float sprintMultiplier, float crouchMultiplier, float acceleration, float deceleration, float jumpForce)
	{
		this.characterBody = characterBody;
		this.moveSpeed = moveSpeed;
		this.sprintMultiplier = sprintMultiplier;
		this.crouchMultiplier = crouchMultiplier;
		this.acceleration = acceleration;
		this.deceleration = deceleration;
		this.jumpForce = jumpForce;
		
		standUpCast?.AddException(characterBody);

		if (playerAnimationTree != null)
			playerAnimationTree.AdvanceExpressionBaseNode = playerAnimationTree.GetPathTo(characterBody);
	}
	#endregion

	#region Public Funcs
	public Vector3 UpdateCharacterSpeed(Vector3 velocity, Vector3 wishDirection, bool wantsToSprint, float delta)
	{
		float speed = moveSpeed;
		if (wantsToSprint)
			speed *= sprintMultiplier;
		if (isCrouching)
			speed *= crouchMultiplier;

		Vector3 horizontal = new(velocity.X, 0f, velocity.Z);
		Vector3 targetHorizontal = wishDirection * speed;
		float rate = wishDirection.IsZeroApprox() ? deceleration : acceleration;
		horizontal = horizontal.MoveToward(targetHorizontal, rate * delta);

		Vector3 targetVelocity = new(horizontal.X, velocity.Y, horizontal.Z);
		
		return targetVelocity;
	}

	public void UpdateMovementAnimation(Vector3 velocity, float delta)
	{
		if (playerAnimationTree == null)
			return;

		UpdateAnimationTree(velocity, delta);
		HandleAiming(delta);

		UpdateCapsuleShape(delta);
	}

	public void Interact()
	{
		if (!playerAnimationTree.Get("parameters/Interact/active").AsBool())
			playerAnimationTree.Set("parameters/Interact/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
	}

	public void ToggleCrouch()
	{
		if (isCrouching && !CanStandUp())
			return;

		isCrouching = !isCrouching;

		playerAnimationTree?.Set(StanceParam, isCrouching ? "Crouching" : "Standing");
	}

	public void Aim() => isAiming = !isAiming;
	
	public void StartJump(Vector3 currentVelocity, float jumpForce)
	{
		if (!jumpTimer.IsStopped())
			return;

		jumpTimer.Start();
		playback?.Travel(JumpStartState);
	}
	public void StopJumpTimer() => jumpTimer?.Stop();
	#endregion

	#region AnimationTree
	private void UpdateAnimationTree(Vector3 velocity, float delta)
	{
		float flatSpeed = new Vector2(velocity.X, velocity.Z).Length();

		float walkTarget = flatSpeed > 0.05f ? 1f : 0f;
		walkVal = Mathf.Lerp(walkVal, walkTarget, animationBlendSpeed * delta);

		playerAnimationTree.Set(MoveStandBlendParam, walkVal);
		playerAnimationTree.Set(MoveCrouchBlendParam, walkVal);

		float walkScale = Mathf.Max(flatSpeed / animWalkSpeed, 0.1f);
		playerAnimationTree.Set(MoveStandSpeedParam, walkScale);
		playerAnimationTree.Set(MoveCrouchSpeedParam, walkScale);

		float airBlend = jumpForce > 0f ? Mathf.Clamp(velocity.Y / jumpForce, 1f, 1f) : 0f;
		playerAnimationTree.Set(AirBlendParam, airBlend);
	}
	#endregion

	#region Crouching
	private bool CanStandUp() => !standUpCast.IsColliding();

	private void UpdateCapsuleShape(float delta)
	{
		if (collisionShape == null || capsuleShape == null)
			return;

		collisionShape.Position = new Vector3(0f, capsuleShape.Height / 2, 0f);
		capsuleShape.Height = Mathf.Lerp(capsuleShape.Height,heightMarker.GlobalPosition.Y - characterBody.GlobalPosition.Y, animationBlendSpeed * delta);
	}
	#endregion

	#region Jumping
	private void BuildJumpTimer()
	{
		jumpTimer.WaitTime = jumpWindup;
		jumpTimer.Autostart = false;
		jumpTimer.OneShot = true;
		jumpTimer.ProcessCallback = Timer.TimerProcessCallback.Physics;
		jumpTimer.Timeout += ApplyJump;
		AddChild(jumpTimer);
	}


	private void ApplyJump()
	{
		Vector3 velocity = characterBody.Velocity;
		velocity.Y = jumpForce;
		characterBody.Velocity = velocity;
	}
	#endregion

	#region Aiming
	private void SetupAimBones()
	{

		if (clavicle != null)
		{
			clavicle.Active = true;
			clavicleInfluence = clavicle.Influence;
		}
		if (upperarm != null)
		{
			upperarm.Active = true;
			upperarmInfluence = upperarm.Influence;
		}
		if (lowerarm != null)
		{
			lowerarm.Active = true;
			lowerarmInfluence = lowerarm.Influence;
		}
		if (hand != null)
		{
			handInfluence = hand.Influence;
			hand.Active = true;
		}
	}

	private void HandleAiming(float delta)
	{
		if (clavicle != null && upperarm != null && lowerarm != null && hand != null && isAiming)
		{
			clavicle.Influence = Mathf.Lerp(clavicle.Influence, clavicleInfluence, aimSpeed * delta);
			upperarm.Influence = Mathf.Lerp(upperarm.Influence, upperarmInfluence, aimSpeed * delta);
			lowerarm.Influence = Mathf.Lerp(lowerarm.Influence, lowerarmInfluence, aimSpeed * delta);
			hand.Influence = Mathf.Lerp(hand.Influence, handInfluence, aimSpeed * delta);
		}
		else if (clavicle != null && upperarm != null && lowerarm != null && hand != null && !isAiming)
		{
			clavicle.Influence = Mathf.Lerp(clavicle.Influence, 0f, aimSpeed * delta);
			upperarm.Influence = Mathf.Lerp(upperarm.Influence, 0f, aimSpeed * delta);
			lowerarm.Influence = Mathf.Lerp(lowerarm.Influence, 0f, aimSpeed * delta);
			hand.Influence = Mathf.Lerp(hand.Influence, 0f, aimSpeed * delta);
		}
	}
	#endregion
}