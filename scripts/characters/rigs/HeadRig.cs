using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/security_camera.svg")]
public partial class HeadRig : BaseRig
{
	[Export] private Skeleton3D skeleton;
	[Export] private StringName boneName = "Socket_Camera";

	[ExportGroup("Camera bob settings")]
	[Export] private Vector3 bobTolerance = new(0.04f, 0.05f, 0.04f);
	[Export(PropertyHint.Range, "1.0, 40.0, 0.5")] private float followSpeed = 12.0f;
	[Export(PropertyHint.Range, "0.1, 10.0, 0.1")] private float recenterSpeed = 2.0f;
	[Export] private Vector3 bobAmount = new(0.1f, 0.2f, 0.1f);
	[Export] private float snapDistance = 0.75f;

	private int boneIndex = -1;
	private Vector3 stance = Vector3.Zero;
	private bool hasSample = false;

	// Eye height: where this node sits when standing, and where it's easing toward now.
	private Vector3 startingPosition;
	private Vector3 targetPosition;

	// True when the animated bone drives Position. Only one system may write Position.
	public bool FollowsBone => boneIndex != -1;


	public override void _Ready()
	{
		// The editor placement is the standing eye height.
		startingPosition = Position;
		targetPosition = Position;

		if (skeleton == null)
		{
			GD.PushWarning($"{GetParent()?.Name}/{Name}: no Skeleton3D assigned, using fixed eye height.");
			return;
		}

		boneIndex = skeleton.FindBone(boneName);
		if (boneIndex == -1)
		{
			GD.PushWarning($"{GetParent()?.Name}/{Name}: bone '{boneName}' not found in {skeleton.Name}, using fixed eye height.");
			return;
		}

		// SkeletonUpdated fires after animations and modifiers have posed the skeleton for this frame, so the camera is never one frame behind the head.
		skeleton.SkeletonUpdated += OnSkeletonUpdated;
	}

	private void OnSkeletonUpdated()
	{
		Node3D body = GetParent() as Node3D;
		Vector3 headWorld = skeleton.GlobalTransform * skeleton.GetBoneGlobalPose(boneIndex).Origin;
		Vector3 raw = body.ToLocal(headWorld);

		if (!hasSample || raw.DistanceTo(stance) > snapDistance)
		{
			stance = raw;
			hasSample = true;
		}

		double delta;
		if (Engine.IsInPhysicsFrame())
			delta = GetPhysicsProcessDeltaTime();
		else
			delta = GetProcessDeltaTime();

		stance += (raw - stance) * (1.0f - Mathf.Exp(-recenterSpeed * (float)delta));
		Vector3 err = raw - stance;
		Vector3 excess = err - err.Clamp(-bobTolerance, bobTolerance);
		stance += excess * (1.0f - Mathf.Exp(-followSpeed * (float)delta));

		Position = stance + (raw - stance) * bobAmount;
	}

	// Connected to MovementRig.StanceChanged. The offset is how far the body's height moved from standing.
	// Ignored in bone-follow mode: the crouch animation moves the head instead.
	public void SetEyeHeightOffset(float heightOffset) => targetPosition = startingPosition + Vector3.Up * heightOffset;

	// Called from CharacterController._Process with the brain's pitch.
	public void ProcessHead(float pitch, double delta, float transitionSpeed)
	{
		Rotation = new Vector3(pitch, 0f, 0f);

		if (FollowsBone)
			return;

		// FPS easing so it moves the same regardless of fps.
		float weight = 1f - Mathf.Exp(-transitionSpeed * (float)delta);
		Position = Position.Lerp(targetPosition, weight);
	}
}