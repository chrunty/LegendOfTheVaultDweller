using Godot;

[GlobalClass]
public partial class SweepState : TurretState
{
	[Export] private State lockOnState, disabledState;
	[Export] private float sweepRange = 45f;
	[Export] private float sweepSpeed = 30f;

	private float targetYaw;


	public override void EnterState()
	{
		EventBus.Instance.TurretsDisabled += OnTurretsDisabled;
		targetYaw = StartingRotationY + Mathf.DegToRad(sweepRange);
		Brain.Destination = Vector3.Inf;
	}

	public override void ExitState()
	{
		EventBus.Instance.TurretsDisabled -= OnTurretsDisabled;
	}

	public override void Tick(double _delta)
	{
		float yaw = Mathf.MoveToward(Brain.Yaw, targetYaw, Mathf.DegToRad(sweepSpeed) * (float)_delta);
		Brain.SetYaw(yaw);

		if (Mathf.IsEqualApprox(yaw, targetYaw))
		{
			float range = Mathf.DegToRad(sweepRange);
			targetYaw = targetYaw > StartingRotationY ? StartingRotationY - range : StartingRotationY + range;
		}

		if (Brain.CanSeeTarget)
			SwitchTo(lockOnState);
	}

	private void OnTurretsDisabled() => SwitchTo(disabledState);
}