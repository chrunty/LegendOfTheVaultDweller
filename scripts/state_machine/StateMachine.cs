using Godot;

[GlobalClass]
public partial class StateMachine : Node
{
	[Export] private State initialState;
	[Export] private State[] states;

	private State activeState;


    public override void _Ready()
    {
        foreach (State childState in states)
			childState.Connect(nameof(State.SwitchState), Callable.From<State>(ChangeState));
    }

    public override void _Process(double delta) => activeState?.Update(delta);
    public override void _PhysicsProcess(double delta) => activeState?.PhysicsUpdate(delta);

	private void ChangeState(State newState)
	{
		if (newState == activeState)
			return;
		
		activeState?.ExitState();
		activeState = newState;
		activeState?.EnterState();
	}
}