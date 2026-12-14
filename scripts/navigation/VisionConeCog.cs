using Godot;

[GlobalClass]
public partial class VisionConeCog : Area3D
{
	[Export] private SphereShape3D shape;
	[Export] private RayCast3D rayCast;
	// How far up from the target's origin (its feet) the eye aims. Roughly chest height.
	// Keep it below the target's crouched height so a crouching player still blocks the ray.
	[Export] private float targetAimHeight = 0.8f;

	private Node3D ignoredParent;
	private float visionDistance;
	private float fovDegrees;


	public void SetupVisionCone(Node3D parent, float distance, float fov)
	{
		ignoredParent = parent;
		visionDistance = distance;
		fovDegrees = fov;
		shape.Radius = distance;
		if (parent is CollisionObject3D collisionObject)
			rayCast.AddException(collisionObject);
	}

	public bool CanSeeTarget(Node3D target)
	{
		if (target == null || !OverlapsBody(target))
			return false;

		Vector3 aimPoint = target.GlobalPosition + Vector3.Up * targetAimHeight;

		// Godot's forward is -Z. The FOV test is horizontal only, so the height gap between
		// the eye and the target can't push a close target out of the cone.
		Vector3 forward = -GlobalTransform.Basis.Z;
		forward.Y = 0f;
		Vector3 toTarget = aimPoint - GlobalPosition;
		toTarget.Y = 0f;

		if (forward.IsZeroApprox() || toTarget.IsZeroApprox())
			return false;

		float minimumDot = Mathf.Cos(Mathf.DegToRad(fovDegrees * 0.5f));
		if (forward.Normalized().Dot(toTarget.Normalized()) < minimumDot)
			return false;

		// Line of sight: aim at the chest, not the feet, so low clutter doesn't block the view.
		rayCast.TargetPosition = rayCast.ToLocal(aimPoint);
		rayCast.ForceRaycastUpdate();
		return rayCast.IsColliding() && rayCast.GetCollider() == target;
	}
}