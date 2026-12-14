using Godot;

[GlobalClass]
public partial class InterceptState : GuardState
{
	[Export] private State searchState, chaseState;


	public override void EnterState()
	{
		Brain.Destination = Brain.LastKnownPosition;

		if (CanCommunicate)
			EventBus.Instance.PlayerSpotted += OnPlayerSpotted;
	}

	public override void ExitState()
	{
		if (CanCommunicate)
			EventBus.Instance.PlayerSpotted -= OnPlayerSpotted;
	}

	public override void Tick(double _delta)
	{
		if (Brain.CanSeeTarget)
		{
			SwitchTo(chaseState);
			return;
		}

		if (Brain.AtDestination)
			SwitchTo(searchState);
	}

	private void OnPlayerSpotted(Node3D player)
	{
		Brain.ReportSighting(player);
		Brain.Destination = Brain.LastKnownPosition;
	}
}