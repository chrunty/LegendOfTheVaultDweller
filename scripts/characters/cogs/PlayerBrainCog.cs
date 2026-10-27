using Godot;

[GlobalClass]
public partial class PlayerBrainCog : BrainCog
{
	[Export] private InputSystem input;
	[Export] private SettingsData settings;
	[Export] private PovCog pov;

	private bool mouseLocked;
	private bool MouseLocked
	{
		get => mouseLocked;
		set
		{
			mouseLocked = value;
			Input.MouseMode = value ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
		}
	}

	public override void Init(CharacterController body)
	{
		base.Init(body);
		MouseLocked = true;
	}

	public override void UpdateLook(double delta)
	{
		Vector2 motion = input.MouseMotion(); // Consume it even when unlocked, so yaw doesn't jump on relock.
		if (!MouseLocked)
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
			MouseLocked = !MouseLocked;
		if (input.DebugKillPressed)
		{
			if (Body.IsAlive) Body.Health.Damage(Body.Health.MaxHealth);
			else Body.Health.ResetHealth();
		}

		if (!MouseLocked)
			return default;

		// Camera-relative movement lives here now, not in the camera.
		Vector3 local = new Vector3(input.MoveDirection.X, 0f, input.MoveDirection.Y);
		return new CharacterIntent
		{
			MoveDirection = local.Rotated(Vector3.Up, Yaw).LimitLength(1f),
			Sprint = input.SprintHeld,
			Jump = input.JumpPressed,
			ToggleCrouch = input.CrouchToggled,
			Interact = input.InteractPressed,
			Attack = input.AttackPressed,
			Aim = input.AimPressed,
			Reload = input.ReloadPressed,
			Holster = input.HolsterPressed,
			UseOffhand = input.UseOffhandItemPressed,
		};
	}
}