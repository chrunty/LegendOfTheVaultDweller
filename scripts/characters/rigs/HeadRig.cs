using Godot;

// The head. Position is eye height, Rotation.X is pitch.
// Every character has one. Only the player's has a camera under it (see PovCog).
// Should be a direct child of the character, not the mesh, so eye height eases instead of snapping.
[GlobalClass, Icon("res://addons/at-icons/node3d/security_camera.svg")]
public partial class HeadRig : BaseRig
{
	// Eye height: where this node sits when standing, and where it's easing toward now.
	private Vector3 startingPosition;
	private Vector3 targetPosition;


	public override void _Ready()
	{
		// The editor placement is the standing eye height.
		startingPosition = Position;
		targetPosition = Position;
	}

	// Connected to MovementRig.StanceChanged. The offset is how far the body's height moved from standing.
	public void SetEyeHeightOffset(float heightOffset)
	{
		targetPosition = startingPosition + Vector3.Up * heightOffset;
	}

	// Called from CharacterController._Process with the brain's pitch.
	public void ProcessHead(float pitch, double delta, float transitionSpeed)
	{
		Rotation = new Vector3(pitch, 0f, 0f);

		// FPS easing so it moves the same regardless of fps.
		float weight = 1f - Mathf.Exp(-transitionSpeed * (float)delta);
		Position = Position.Lerp(targetPosition, weight);
	}
}