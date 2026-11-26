using Godot;

public partial class EventBus : Node
{
	public static EventBus Instance { get; private set; }

	#region Ui
	[Signal] public delegate void ConnectPlayerToSystemsEventHandler
		(CharacterController player);

	[Signal] public delegate void PlayerOpenedInventoryEventHandler();
	[Signal] public delegate void PlayerOpenedContainerEventHandler
		(InventoryRig container);
	[Signal] public delegate void PlayerClosedUiEventHandler();
	#endregion

	#region Player
	[Signal] public delegate void FreezePlayerEventHandler();
	[Signal] public delegate void UnfreezePlayerEventHandler();
	#endregion


	public override void _EnterTree()
	{
		if (Instance != null && IsInstanceValid(Instance))
		{
			QueueFree();
			return;
		}
		Instance = this;
	}

    public override void _ExitTree()
    {
        if (Instance != this && IsInstanceValid(Instance))
			return;
		Instance = null;
    }
}
