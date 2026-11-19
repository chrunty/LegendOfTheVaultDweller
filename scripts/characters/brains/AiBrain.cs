using Godot;

[GlobalClass]
public partial class AiBrain : BaseBrain
{
	public enum BehaviorState { Idle, Patrol, Flee, Alert, Hostile }

	#region Export Variables
	[Export] private NavigationAgent3D navAgent;
	[Export] private float turnSpeed = 8f;
	[Export] private float stopDistance = 2f;
	[Export] private float attackRange = 12f;
	#endregion

	#region Private Variables
	public BehaviorState currentState = BehaviorState.Idle;
	public Node3D Target { get; private set; }
	#endregion

	
	#region Public Update Methods
	public override void UpdateLook(double delta)
	{
		if (Target == null || !Body.CheckIsAlive())
			return;

		Vector3 toTarget = Target.GlobalPosition - Body.GlobalPosition;
		float desiredYaw = Mathf.Atan2(-toTarget.X, -toTarget.Z);
		Yaw = Mathf.LerpAngle(Yaw, desiredYaw, 1f - Mathf.Exp(-turnSpeed * (float)delta));
	}

	public override CharacterIntent UpdateIntent(double delta)
	{
		if (Target == null || !Body.CheckIsAlive())
			return default;

		navAgent.TargetPosition = Target.GlobalPosition;
		Vector3 toNext = navAgent.GetNextPathPosition() - Body.GlobalPosition;
		toNext.Y = 0f;

		float distance = Body.GlobalPosition.DistanceTo(Target.GlobalPosition);
		return new CharacterIntent
		{
			MoveDirection = distance > stopDistance ? toNext.Normalized() : Vector3.Zero,
			Attack = distance <= attackRange,
		};
	}
	#endregion
}