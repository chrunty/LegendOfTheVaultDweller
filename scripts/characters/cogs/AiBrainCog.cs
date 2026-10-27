using Godot;

[GlobalClass]
public partial class AiBrainCog : BrainCog
{
	[Export] private NavigationAgent3D navAgent;
	[Export] private float turnSpeed = 8f;
	[Export] private float stopDistance = 2f;
	[Export] private float attackRange = 12f;

	public Node3D Target { get; set; }

	public override void UpdateLook(double delta)
	{
		if (Target == null || !Body.IsAlive)
			return;

		Vector3 toTarget = Target.GlobalPosition - Body.GlobalPosition;
		float desiredYaw = Mathf.Atan2(-toTarget.X, -toTarget.Z); // Godot's forward is -Z.
		Yaw = Mathf.LerpAngle(Yaw, desiredYaw, 1f - Mathf.Exp(-turnSpeed * (float)delta));
		// Set Pitch the same way once it needs to aim up or down at things.
	}

	public override CharacterIntent UpdateIntent(double delta)
	{
		if (Target == null || !Body.IsAlive)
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
}