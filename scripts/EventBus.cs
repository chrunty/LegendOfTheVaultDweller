using Godot;

[GlobalClass]
public partial class EventBus : Node
{
	public static EventBus Instance {get; private set; }

	[Signal] public delegate void FreezePlayerEventHandler();
	[Signal] public delegate void UnfreezePlayerEventHandler();

	public override void _Ready() => Instance = this;
}
