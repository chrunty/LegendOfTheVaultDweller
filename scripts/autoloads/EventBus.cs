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
	#endregion

	#region Hud
	[Signal] public delegate void HealthUpdatedEventHandler
		(float currentHealth, float maxHealth);
	[Signal] public delegate void MainHandUpdatedEventHandler
		(ItemData item);
	[Signal] public delegate void AmmoUpdatedEventHandler
		(float currentAmmo, float maxAmmo);
	#endregion

	#region Player
	[Signal] public delegate void FreezePlayerEventHandler();
	[Signal] public delegate void UnfreezePlayerEventHandler();

	[Signal] public delegate void EnterUiModeEventHandler();
	[Signal] public delegate void ExitUiModeEventHandler();
	#endregion

	[Signal] public delegate void OpenMainMenuEventHandler();
	[Signal] public delegate void CloseUiEventHandler();

	[Signal] public delegate void GameStartedEventHandler();
	[Signal] public delegate void GamePausedEventHandler();
	[Signal] public delegate void GameUnpausedEventHandler();
	[Signal] public delegate void GameWonEventHandler();
	[Signal] public delegate void PlayerSpottedEventHandler();
	[Signal] public delegate void PlayerCaughtEventHandler();
	[Signal] public delegate void SaveToScoreboardEventHandler(float time, int deaths);


	[Signal] public delegate void PlayerDiedEventHandler();
	[Signal] public delegate void PlayerShotEventHandler(float dmg);
	[Signal] public delegate void CheckpointReachedEventHandler();
	[Signal] public delegate void TurretsDisabledEventHandler();

	[Signal] public delegate void ResetLevelEventHandler();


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
