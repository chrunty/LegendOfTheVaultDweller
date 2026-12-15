using Godot;

[GlobalClass]
public partial class PatrolState : GuardState
{
	[Export] private State interceptState, chaseState;
	[Export] private Marker3D[] routeMarkers = [];

	private int currentStopIndex = 0;


	public override void EnterState()
	{
		Brain.LastKnownPosition = Vector3.Inf;

		if (CanCommunicate)
			EventBus.Instance.PlayerSpotted += OnPlayerSpotted;

		if (routeMarkers.Length == 0)
		{
			Brain.Destination = Vector3.Inf;
			return;
		}

		currentStopIndex = 0;
		float closestDistanceSquared = float.MaxValue;
		for (int i = 0; i < routeMarkers.Length; i++)
		{
			float distanceSquared = Character.GlobalPosition.DistanceSquaredTo(routeMarkers[i].GlobalPosition);
			if (distanceSquared < closestDistanceSquared)
			{
				closestDistanceSquared = distanceSquared;
				currentStopIndex = i;
			}
		}

		Brain.Destination = routeMarkers[currentStopIndex].GlobalPosition;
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

		if (routeMarkers.Length > 0 && Brain.AtDestination)
		{
			currentStopIndex = (currentStopIndex + 1) % routeMarkers.Length;
			Brain.Destination = routeMarkers[currentStopIndex].GlobalPosition;
		}
	}

	private void OnPlayerSpotted()
	{
		Brain.ReportSighting();
		SwitchTo(interceptState);
	}
}