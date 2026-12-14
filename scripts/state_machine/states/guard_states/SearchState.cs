using Godot;

[GlobalClass]
public partial class SearchState : GuardState
{
	[Export] private State patrolState, chaseState, interceptState;
	[Export] private float searchSeconds = 5f;

	private float timeSearching = 0f;


	public override void EnterState()
	{
		timeSearching = 0f;

		if (CanCommunicate)
			EventBus.Instance.PlayerSpotted += OnPlayerSpotted;
	}

	public override void ExitState()
	{
		if (CanCommunicate)
			EventBus.Instance.PlayerSpotted -= OnPlayerSpotted;
	}

	public override void Tick(double delta)
	{
		if (Brain.CanSeeTarget)
		{
			SwitchTo(chaseState);
			return;
		}

		timeSearching += (float)delta;
		if (timeSearching > searchSeconds)
			SwitchTo(patrolState);
	}

	private void OnPlayerSpotted(Node3D player)
	{
		Brain.ReportSighting(player);
		SwitchTo(interceptState);
	}
}