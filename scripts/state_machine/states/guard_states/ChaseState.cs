using Godot;

[GlobalClass]
public partial class ChaseState : GuardState
{
	[Export] private State searchState, patrolState;
	[Export] private float memorySeconds = 5f;
	[Export] private float catchDistance = 1f;

	private float timeSinceSeen = 0f;


	public override void EnterState()
	{
		timeSinceSeen = 0f;
		Brain.Destination = Brain.LastKnownPosition;

		if (CanCommunicate)
			EventBus.Instance.EmitSignal(EventBus.SignalName.PlayerSpotted, Target);
	}

	public override void ExitState()
	{
		Brain.Destination = Vector3.Inf;
	}

	public override void Tick(double delta)
	{
		Brain.Destination = Brain.LastKnownPosition;

		if (Brain.DistanceToTarget <= catchDistance)
		{
			EventBus.Instance.EmitSignal(EventBus.SignalName.PlayerCaught);
			SwitchTo(patrolState);
			return;
		}

		if (Brain.CanSeeTarget)
		{
			timeSinceSeen = 0f;
			return;
		}

		timeSinceSeen += (float)delta;

		if (timeSinceSeen > memorySeconds || Brain.AtDestination)
			SwitchTo(CanCommunicate ? searchState : patrolState);
	}
}