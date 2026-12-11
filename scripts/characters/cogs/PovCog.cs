using Godot;

// The player's camera: first/third person switching and FOV. Player scene only.
// The camera and the third person marker should both be direct children of HeadRig,
// so their positions are in the same space.
[GlobalClass, Icon("res://addons/at-icons/node/security_camera.svg")]
public partial class PovCog : BaseCog
{
	[ExportCategory("Required Camera Nodes")]
	[Export] private Camera3D camera = null;
	[Export] private Marker3D thirdPersonCameraMarker = null;
	[Export] private RayCast3D thirdPersonCameraCollisonCast = null;

	[ExportCategory("Settings")]
	[Export] private float transitionSpeed = 10f;

	public bool Validated => camera != null && thirdPersonCameraMarker != null;
	public bool IsThirdPerson { get; private set; } = false;

	// Where the camera sits in first person, in HeadRig's local space.
	private Vector3 firstPersonCameraOffset;
	private float firstPersonFov = 65f;
	private float thirdPersonFov = 55f;

	public void TogglePov() => IsThirdPerson = !IsThirdPerson;


	private void PrintMissingDependencies()
	{
		if (camera == null)
			GD.Print($"{Name} is missing its Camera3D.");
		if (thirdPersonCameraMarker == null)
			GD.Print($"{Name} is missing its third person camera Marker3D.");
	}

	public override void _Ready()
	{
		PrintMissingDependencies();
		if (!Validated)
		{
			SetProcess(false);
			return;
		}

		// The editor placement of the camera is the first person spot.
		firstPersonCameraOffset = camera.Position;
	}

	public void PassFovSettings(float firstPersonFov, float thirdPersonFov)
	{
		this.firstPersonFov = firstPersonFov;
		this.thirdPersonFov = thirdPersonFov;
	}

	public override void _Process(double delta)
	{
		// FPS easing so it moves the same regardless of fps.
		float weight = 1f - Mathf.Exp(-transitionSpeed * (float)delta);

		camera.Fov = IsThirdPerson ? thirdPersonFov : firstPersonFov;
		Vector3 cameraTarget = IsThirdPerson ? thirdPersonCameraMarker.Position : firstPersonCameraOffset;

		if (IsThirdPerson && thirdPersonCameraCollisonCast != null && thirdPersonCameraCollisonCast.IsColliding())
		{
			// Keep the camera slightly in front of the hit surface to avoid clipping.
			Vector3 safePoint = thirdPersonCameraCollisonCast.GetCollisionPoint()
				+ thirdPersonCameraCollisonCast.GetCollisionNormal() * 0.1f;
			cameraTarget = camera.GetParent<Node3D>().ToLocal(safePoint);
		}

		camera.Position = camera.Position.Lerp(cameraTarget, weight);
	}
}
