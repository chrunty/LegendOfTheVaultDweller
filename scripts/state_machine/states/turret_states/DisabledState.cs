using Godot;

[GlobalClass]
public partial class DisabledState : TurretState
{
	[Export] private State sweepState;

	public override void EnterState()
	{
		EventBus.Instance.GameWon += OnGameWon;
	}

	public override void ExitState()
	{
		EventBus.Instance.GameWon -= OnGameWon;
	}

	public override void Tick(double _delta)
	{
		
	}

	private void OnGameWon()
	{
		SwitchTo(sweepState);
	}
}
