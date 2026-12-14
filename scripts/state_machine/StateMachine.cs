using Godot;
using Godot.Collections;

[GlobalClass]
public partial class StateMachine : Node
{
	[Export] private State initialState;
	[Export] private bool logTransitions = false;

	private Array<State> states = [];
	private State activeState;
	private Node3D character;


	public void Init(Node3D owner)
	{
		character = owner;

		foreach (Node child in GetChildren())
		{
			if (child is State state)
				states.Add(state);
		}

		if (states.Count == 0)
			return;

		foreach (State childState in states)
		{
			childState.Init(owner);
			childState.Connect(nameof(State.SwitchState), Callable.From<State>(ChangeState));
		}

		ChangeState(initialState);
	}

	public void Tick(double delta) => activeState?.Tick(delta);

	private void ChangeState(State newState)
	{
		if (newState == null)
		{
			GD.PushWarning($"{character?.Name}: tried to switch to a null state. Check the state links in the inspector.");
			return;
		}

		if (newState == activeState)
			return;

		if (logTransitions)
			GD.Print($"{character?.Name}: {activeState?.Name} -> {newState.Name}");

		activeState?.ExitState();
		activeState = newState;
		activeState.EnterState();
	}
}