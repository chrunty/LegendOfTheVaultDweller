using System.Reflection.Metadata;
using Godot;

// FIXME: Crouching: my mesh adjustments work but not my collision shape adjustments.
[GlobalClass, Icon("res://addons/at-icons/node3d/arrow_cross.svg")]
public partial class MovementRig : BaseRig
{
	private enum CurrentAnimationState { Idle, Walking, Jumping }

	#region Export Variables
	// How far the body's height moved from standing: 0 when standing, negative when crouched.
	[Signal] public delegate void StanceChangedEventHandler(float heightOffset);

	[ExportCategory("Required Movement Nodes")]
	[Export] private CollisionShape3D collisionShape = null;
	[Export] private AnimationTree meshAnimations = null;
	[Export] private LookAtModifier3D clavicle, upperarm, lowerarm, hand;
	[Export] private Marker3D heightMarker = null;
	[Export] private RayCast3D standUpCast = null;

	[ExportGroup("Animation Settings")]
	[Export] private float animationBlendSpeed = 15f;

	[ExportGroup("Aim Settings")]
	[Export] private float aimSpeed = 4.75f;
	#endregion

	#region Animation Varaibles
	private CurrentAnimationState currentAnimationState = CurrentAnimationState.Idle;
	private float walkVal = 0f;
	private float crouchVal = 0f;
	#endregion

	private CharacterBody3D characterBody;
	private CapsuleShape3D capsuleShape;

	#region Character Data
	private float moveSpeed, sprintMultiplier, crouchMultiplier, acceleration, deceleration;
	#endregion

	#region Walk Variables
	const float slideDistance = 0.9f;
	const float slideFrames = 16f;
	const float blenderFps = 24f;
	const float amimWalkSpeed = slideDistance / (slideFrames / blenderFps);
	#endregion

	#region Crouch Variables
	private bool isCrouching = false;
	private float crouchWalkVal = 0f;
	#endregion

	#region Jump Variables
	private Timer jumpTimer = new();
	private float waitTime = 0.25f;
	private bool autoStart = false;
	private bool oneShot = true;
	private Vector3 jumpVelocity;
	private float jumpForce;
	#endregion

	#region Aim Variables
	private float clavicleInfluence, upperarmInfluence, lowerarmInfluence, handInfluence;
	private bool isAiming = true;
	#endregion


	#region Ready
	public override void _Ready()
	{
		capsuleShape = collisionShape.Shape as CapsuleShape3D;
		standUpCast.AddException(characterBody);

		BuildJumpTimer(waitTime, autoStart, oneShot);
		SetupAimBones();
	}
	#endregion

	private void SetupAimBones()
	{
		clavicle.Active = true;
		upperarm.Active = true;
		lowerarm.Active = true;
		hand.Active = true;

		clavicleInfluence = clavicle.Influence;
		upperarmInfluence = upperarm.Influence;
		lowerarmInfluence = lowerarm.Influence;
		handInfluence = hand.Influence;
	}

	#region Initialization
	public void PassDependencies(CharacterBody3D characterBody, float moveSpeed, float sprintMultiplier, float crouchMultiplier, float acceleration, float deceleration)
	{
		this.characterBody = characterBody;
		this.moveSpeed = moveSpeed;
		this.sprintMultiplier = sprintMultiplier;
		this.crouchMultiplier = crouchMultiplier;
		this.acceleration = acceleration;
		this.deceleration = deceleration;
	}
	#endregion

	#region Public Updates
	public Vector3 UpdateCharacterSpeed(Vector3 velocity, Vector3 wishDirection, bool wantsToSprint, double delta)
	{
		float speed = moveSpeed;
		if (wantsToSprint)
			speed *= sprintMultiplier;
		if (isCrouching)
			speed *= crouchMultiplier;

		Vector3 horizontal = new(velocity.X, 0f, velocity.Z);
		Vector3 targetHorizontal = wishDirection * speed;
		float rate = wishDirection.IsZeroApprox() ? deceleration : acceleration;
		horizontal = horizontal.MoveToward(targetHorizontal, rate * (float)delta);

		Vector3 targetVelocity = new(horizontal.X, velocity.Y, horizontal.Z);
		
		return targetVelocity;
	}

	public void UpdateMovementAnimation(Vector3 velocity, float delta)
	{
		if (meshAnimations == null)
			return;

		CurrentAnimationState lastAnimationState = currentAnimationState;

		if ((velocity.X != 0f || velocity.Z != 0f) && characterBody.IsOnFloor())
			currentAnimationState = CurrentAnimationState.Walking;
		else
			currentAnimationState = CurrentAnimationState.Idle;
		
		if (!characterBody.IsOnFloor() && currentAnimationState != CurrentAnimationState.Jumping)
		{
			currentAnimationState = CurrentAnimationState.Jumping;
			meshAnimations?.Set("parameters/OneShot/request", 1);
		}

		switch (currentAnimationState)
		{
			case CurrentAnimationState.Idle:
				walkVal = Mathf.Lerp(walkVal, 0f, animationBlendSpeed * (float)delta);
				break;
			case CurrentAnimationState.Walking:
				walkVal = Mathf.Lerp(walkVal, 1f, animationBlendSpeed * (float)delta);
				break;
			case CurrentAnimationState.Jumping:
				walkVal = Mathf.Lerp(walkVal, 0f, animationBlendSpeed * (float)delta);
				break;
		}

		if (isCrouching)
			crouchVal = Mathf.Lerp(crouchVal, 1f, animationBlendSpeed * (float)delta);
		else
			crouchVal = Mathf.Lerp(crouchVal, 0f, animationBlendSpeed * (float)delta);

		if (isCrouching && currentAnimationState == CurrentAnimationState.Walking)
			crouchWalkVal = Mathf.Lerp(crouchWalkVal, 1f, animationBlendSpeed * (float)delta);
		else if (!isCrouching || currentAnimationState != CurrentAnimationState.Walking)
			crouchWalkVal = Mathf.Lerp(crouchWalkVal, 0f, animationBlendSpeed * (float)delta);

		if (isAiming)
		{
			clavicle.Influence = Mathf.Lerp(clavicle.Influence, clavicleInfluence, aimSpeed * (float)delta);
			upperarm.Influence = Mathf.Lerp(upperarm.Influence, upperarmInfluence, aimSpeed * (float)delta);
			lowerarm.Influence = Mathf.Lerp(lowerarm.Influence, lowerarmInfluence, aimSpeed * (float)delta);
			hand.Influence = Mathf.Lerp(hand.Influence, handInfluence, aimSpeed * (float)delta);
		}
		else
		{
			clavicle.Influence = Mathf.Lerp(clavicle.Influence, 0f, aimSpeed * (float)delta);
			upperarm.Influence = Mathf.Lerp(upperarm.Influence, 0f, aimSpeed * (float)delta);
			lowerarm.Influence = Mathf.Lerp(lowerarm.Influence, 0f, aimSpeed * (float)delta);
			hand.Influence = Mathf.Lerp(hand.Influence, 0f, aimSpeed * (float)delta);
		}

		meshAnimations?.Set("parameters/Walking/blend_amount", walkVal);
		meshAnimations?.Set("parameters/Crouching/blend_amount", crouchVal);
		meshAnimations?.Set("parameters/CrouchWalking/blend_amount", crouchWalkVal);

		float speed = new Vector2(velocity.X, velocity.Z).Length();

		meshAnimations?.Set("parameters/WalkSpeed/scale", Mathf.Max(speed / amimWalkSpeed, 0.1f));
		meshAnimations?.Set("parameters/CrouchWalkSpeed/scale", Mathf.Max(speed / amimWalkSpeed, 0.1f));

		capsuleShape.Height = Mathf.Lerp(capsuleShape.Height,heightMarker.GlobalPosition.Y - characterBody.GlobalPosition.Y, animationBlendSpeed * (float)delta);
		collisionShape.Position = new Vector3(0f, capsuleShape.Height / 2, 0f);
	}
	#endregion

	#region Public Actions
	public void ToggleCrouch()
	{
		if (isCrouching && !CanStandUp())
			return;

		isCrouching = !isCrouching;
	}

	public void Aim()
	{
		isAiming = !isAiming;
	}

	public void StartJump(Vector3 currentVelocity, float jumpForce)
	{
		jumpVelocity = currentVelocity;
		this.jumpForce = jumpForce;
		jumpTimer.Start();
	}

	public void StopJumpTimer() => jumpTimer?.Stop();
	#endregion

	#region Private Helpers
	private Vector3 Jump(Vector3 currentVelocity, float jumpForce)
	{
		return currentVelocity += new Vector3(1, jumpForce, 1);
	}
	private void BuildJumpTimer(float waitTime, bool autoStart, bool oneShot)
	{
		jumpTimer.WaitTime = 0.25f;
		jumpTimer.Autostart = false;
		jumpTimer.OneShot = true;
		jumpTimer.Timeout += OnJumpTimerTimeout;
		AddChild(jumpTimer);
	}
	
	private void OnJumpTimerTimeout() => characterBody.Velocity = Jump(jumpVelocity, jumpForce);

	private bool CanStandUp()
	{
		return !standUpCast.IsColliding();
	}
	#endregion
}