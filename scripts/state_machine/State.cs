using Godot;

[GlobalClass]
public partial class State : Node
{
	[Signal] public delegate void SwitchStateEventHandler(State state);

	public virtual void EnterState() {}
	public virtual void ExitState() {}
	public virtual void Update(double _delta) {}
	public virtual void PhysicsUpdate(double _delta) {}
}
