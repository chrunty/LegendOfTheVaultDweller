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

	public override void Tick(double delta)
	{
		Brain.Destination = Brain.LastKnownPosition;

		// Caught means actually close to the player, checked every tick, seen or not.
		if (Brain.DistanceToTarget <= catchDistance)
		{
			EventBus.Instance.EmitSignal(EventBus.SignalName.PlayerCaught);
			SwitchTo(CanCommunicate ? searchState : patrolState);
			return;
		}

		if (Brain.CanSeeTarget)
		{
			timeSinceSeen = 0f;
			return;
		}

		timeSinceSeen += (float)delta;

		// Reached the last place it saw the player, or forgot about them: give up.
		if (timeSinceSeen > memorySeconds || Brain.AtDestination)
			SwitchTo(CanCommunicate ? searchState : patrolState);
	}
}