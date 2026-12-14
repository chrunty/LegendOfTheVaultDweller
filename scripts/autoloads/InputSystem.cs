using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/push_button.svg")]
public partial class InputSystem : Node
{
	public Vector2 MoveDirection { get; private set; } = Vector2.Zero;
	public bool JumpPressed { get; private set; } = false;
	public bool SprintHeld { get; private set; } = false;
	public bool CrouchToggled { get; private set; } = false;
	public bool AttackPressed { get; private set; } = false;
	public bool ReloadPressed { get; private set; } = false;
	public bool HolsterPressed { get; private set; } = false;
	public bool UseOffhandItemPressed { get; private set; } = false;
	public bool AimPressed { get; private set; } = false;
	public bool InteractPressed { get; private set; } = false;
	public bool ChangePovPressed { get; private set; } = false;
	public bool LightToggled { get; private set; } = false;
	public bool InventoryMenuPressed { get; private set; } = false;
	public bool PauseMenuPressed { get; private set; } = false;
	public bool CloseUiPressed { get; private set; } = false;
	public bool OpenMainMenuPressed { get; private set;} = false;

	public bool DebugMouseLockTogglePressed { get; private set; } = false; // HACK: Debug mouse lock toggle input for testing the mouse lock system.
	public bool DebugKillPressed { get; private set; } = false; // HACK: Debug kill input for testing the health system.
	
	private Vector2 accumulatedMouseMotion = Vector2.Zero;

	private bool holsterTriggered = false;
	private float holsterTimer = 0f;
	private readonly float holsterThreshold = 0.6f;


	public override void _UnhandledInput(InputEvent @event)
	{
		// Process the mouse movement to rotate the CharacterBody3D and pivot the cameraAnchor.
		if (@event is InputEventMouseMotion mouse_motion)
			accumulatedMouseMotion += mouse_motion.Relative;
	}

	public Vector2 MouseMotion()
	{
		Vector2 motion = accumulatedMouseMotion;
		accumulatedMouseMotion = Vector2.Zero;
		return motion;
	}

	public void ProcessInputActions(double delta)
	{
		MoveDirection = Input.GetVector("move_left", "move_right", "move_forwards", "move_backwards");

		// Handle held inputs.
		// HACK: DISABLED FOR ASSIGNMENTS
		// SprintHeld = Input.IsActionPressed("sprint");
		AimPressed = Input.IsActionPressed("aim");

		// Handle single press inputs.
		JumpPressed = Input.IsActionJustPressed("jump");
		CrouchToggled = Input.IsActionJustPressed("crouch_toggle");

		InteractPressed = Input.IsActionJustPressed("interact");
		AttackPressed = Input.IsActionJustPressed("attack");

		UseOffhandItemPressed = Input.IsActionJustPressed("use_offhand_item");

		ChangePovPressed = Input.IsActionJustPressed("change_pov");
		LightToggled = Input.IsActionJustPressed("light_toggle");

		InventoryMenuPressed = Input.IsActionJustPressed("inventory_menu");
		PauseMenuPressed = Input.IsActionJustPressed("pause_menu");

		CloseUiPressed = Input.IsActionJustPressed("exit_ui");
		OpenMainMenuPressed = Input.IsActionJustPressed("open_main_menu");

		// DebugMouseLockTogglePressed = Input.IsActionJustPressed("debug_mouse_lock_toggle");
		// DebugKillPressed = Input.IsActionJustPressed("debug_kill");

		// Handle reload and holster inputs.
		ReloadPressed = false;
		HolsterPressed = false;
		if (Input.IsActionPressed("reload_holster"))
		{
			holsterTimer += (float)delta;
			if (holsterTimer >= holsterThreshold && !holsterTriggered)
			{	
				HolsterPressed = true;
				holsterTriggered = true;
			}
		}
		else
		{
			if (Input.IsActionJustReleased("reload_holster") && !holsterTriggered && holsterTimer < holsterThreshold)
				ReloadPressed = true;
			
			holsterTimer = 0f;
			holsterTriggered = false;
		}
	}
}
