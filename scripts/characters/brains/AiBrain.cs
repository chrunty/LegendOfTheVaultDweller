using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class AiBrain : BaseBrain
{
	#region Export Variables
	[Export] private StateMachine stateMachine;
	[Export] public Node3D Target;
	[Export] public bool CanMove = true;
	[Export] public bool CanCommunicate;

	[Export] private NavigationAgent3D navAgent;
	[Export] private float turnSpeed = 8f;
	[Export] private float stopDistance = 0.1f;
	[Export] private float arriveDistance = 0.25f;
	[Export] private float attackRange = 12f;

	[Export] private VisionConeCog visionConeCog;
	[Export] public float VisionDistance = 5f;
	[Export] private float fovDegrees = 90.0f;

	[Export] private Area3D interactZone;
	#endregion

	#region Public Variables
	public Vector3 Destination = Vector3.Inf;
	public Vector3 LastKnownPosition = Vector3.Inf;
	public bool CanSeeTarget { get; private set; }
	public bool AtDestination => Destination != Vector3.Inf && FlatDistanceTo(Destination) <= arriveDistance;
	public float DistanceToTarget => Target == null ? float.MaxValue : Body.GlobalPosition.DistanceTo(Target.GlobalPosition);
	#endregion


	public override void Init(CharacterController owner)
	{
		base.Init(owner);
		visionConeCog?.SetupVisionCone(owner, VisionDistance, fovDegrees);
		stateMachine?.Init(owner);
	}

	public override void Tick(double delta)
	{
		if (!Body.CheckIsAlive())
			return;

		CanSeeTarget = Target != null && visionConeCog != null && visionConeCog.CanSeeTarget(Target);
		if (CanSeeTarget)
			LastKnownPosition = Target.GlobalPosition;

		stateMachine?.Tick(delta);

		if (interactZone.HasOverlappingAreas())
		{
			Array<Area3D> interactables = interactZone.GetOverlappingAreas();
			foreach (Area3D point in interactables)
			{
				ActionPointCog actionPoint = point as ActionPointCog;
				DoorRig door = actionPoint.Parent.GetRig<DoorRig>();

				if (door != null && door.DoorState == DoorRig.DoorStates.Closed)
				{
					door.OpenDoor();
					GD.Print("ai opened door");
				}
			}
		}
	}

	public void ReportSighting()
	{
		LastKnownPosition = Target.GlobalPosition;
	}

	#region Public Update Methods
	public override void UpdateLook(double delta)
	{
		if (Destination == Vector3.Inf || !Body.CheckIsAlive())
			return;

		Vector3 toDestination = Destination - Body.GlobalPosition;
		toDestination.Y = 0f;

		if (toDestination.Length() <= arriveDistance)
			return;

		float desiredYaw = Mathf.Atan2(-toDestination.X, -toDestination.Z);
		Yaw = Mathf.LerpAngle(Yaw, desiredYaw, 1f - Mathf.Exp(-turnSpeed * (float)delta));
	}

	public override CharacterIntent UpdateIntent(double delta)
	{
		if (!CanMove)
			return new CharacterIntent();

		if (Destination == Vector3.Inf || !Body.CheckIsAlive())
			return default;

		navAgent.TargetPosition = Destination;
		Vector3 toNext = navAgent.GetNextPathPosition() - Body.GlobalPosition;
		toNext.Y = 0f;

		return new CharacterIntent
		{
			MoveDirection = FlatDistanceTo(Destination) > stopDistance ? toNext.Normalized() : Vector3.Zero,
		};
	}
	#endregion
	public void SetYaw(float radians) => Yaw = radians;
	
	private float FlatDistanceTo(Vector3 point)
	{
		Vector3 offset = point - Body.GlobalPosition;
		offset.Y = 0f;
		return offset.Length();
	}
}