using Godot;

[GlobalClass]
public partial class State : Node
{
	[Signal] public delegate void SwitchStateEventHandler(State state);

	public virtual void Init(Node3D owner) {}
	public virtual void EnterState() {}
	public virtual void ExitState() {}
	public virtual void Tick(double _delta) {}

	protected void SwitchTo(State next) => EmitSignal(SignalName.SwitchState, next);
}