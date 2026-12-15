using Godot;

[GlobalClass]
public partial class LockOnState : TurretState
{
	[Export] private State fireState, sweepState;
	[Export] private AudioStreamPlayer3D sfx;

	private float timeLockedOn = 0f;
	private float timeToShoot = 2f;

	public override void EnterState()
	{
		timeLockedOn = 0f;
		sfx.Play();
	}

	public override void ExitState()
	{
		sfx.Playing = false;
	}

	public override void Tick(double _delta)
	{
		timeLockedOn += (float)_delta;
		Character.LookAt(Target.GlobalPosition);

		Brain.Destination = Target.GlobalPosition;

		if (timeLockedOn >= timeToShoot)
			SwitchTo(fireState);
		
		if (!Brain.CanSeeTarget)
			SwitchTo(sweepState);
	}
}
