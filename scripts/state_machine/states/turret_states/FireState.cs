using Godot;

[GlobalClass]
public partial class FireState : TurretState
{
	[Export] private State sweepState;
	[Export] private Light3D leftBarrel, rightBarrel;
	[Export] private AudioStreamPlayer3D sfx;

	private double timer;
	private const double tickInterval = 0.08f;

	public override void EnterState()
	{
		leftBarrel.Visible = true;
		sfx.Play();
	}

	public override void ExitState()
	{
		leftBarrel.Visible = false;
		rightBarrel.Visible = false;
		sfx.Playing = false;
	}

	public override void Tick(double _delta)
	{
		timer += _delta;
		if (timer >= tickInterval)
		{
			timer -= tickInterval;
			Shoot();
		}

		Brain.Destination = Target.GlobalPosition;

		if (!Brain.CanSeeTarget)
			SwitchTo(sweepState);
	}

	private void Shoot()
	{
		leftBarrel.Visible = !leftBarrel.Visible;
		rightBarrel.Visible = !rightBarrel.Visible;
		EventBus.Instance.EmitSignal(EventBus.SignalName.PlayerShot, 5f);
	}
}
