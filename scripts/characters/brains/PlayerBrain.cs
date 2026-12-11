using Godot;

[GlobalClass]
public partial class PlayerBrain : BaseBrain
{
	#region Export Variables
	[Export] private InputSystem input;
	[Export] private SettingsData settings;
	[Export] private PovCog pov;
	#endregion

	#region Mouse Lock Variables
	private bool isMouseLocked;
	public bool IsMouseLocked
	{
		get => isMouseLocked;
		set
		{
			isMouseLocked = value;
			Input.MouseMode = isMouseLocked ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
		}
	}
	#endregion


	#region Public Init Methods
	public override void Init(CharacterController body)
	{
		base.Init(body);
		IsMouseLocked = true;

		EventBus.Instance.EnterUiMode += OnEnterUiMode;
		EventBus.Instance.ExitUiMode += OnExitUiMode;
	}
	#endregion

	#region Public Update Methods
	public override void UpdateLook(double delta)
	{
		Vector2 motion = input.MouseMotion();
		if (!IsMouseLocked)
			return;

		Yaw = Mathf.Wrap(Yaw - motion.X * settings.MouseSensitivity, -Mathf.Pi, Mathf.Pi);
		Pitch = Mathf.Clamp(Pitch - motion.Y * settings.MouseSensitivity,
			Mathf.DegToRad(settings.MinPitch), Mathf.DegToRad(settings.MaxPitch));
	}

	public override CharacterIntent UpdateIntent(double delta)
	{
		input.ProcessInputActions(delta);

		if (input.ChangePovPressed)
			pov.TogglePov();
		if (input.DebugMouseLockTogglePressed)
			IsMouseLocked = !IsMouseLocked;
		if (input.CloseUiPressed)
			EventBus.Instance.EmitSignal(EventBus.SignalName.CloseUi);
		if (input.OpenMainMenuPressed)
			EventBus.Instance.EmitSignal(EventBus.SignalName.OpenMainMenu);

		if (!IsMouseLocked)
			return default;

		Vector3 local = new Vector3(input.MoveDirection.X, 0f, input.MoveDirection.Y);
		return new CharacterIntent
		{
			MoveDirection = local.Rotated(Vector3.Up, Yaw).LimitLength(1f),
			Sprint = input.SprintHeld,
			Jump = input.JumpPressed,
			Crouch = input.CrouchToggled,
			Interact = input.InteractPressed,
			Attack = input.AttackPressed,
			Aim = input.AimPressed,
			Reload = input.ReloadPressed,
			Holster = input.HolsterPressed,
			UseOffhand = input.UseOffhandItemPressed,
			Inventory = input.InventoryMenuPressed,
		};
	}
	#endregion

	private void OnEnterUiMode() => IsMouseLocked = false;
	private void OnExitUiMode() => IsMouseLocked = true;
}