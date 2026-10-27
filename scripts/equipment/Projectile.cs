using Godot;

[GlobalClass]
public partial class Projectile : Node3D
{
	[ExportCategory("Required Projectile Components")]
	[Export] private MeshInstance3D meshInstance3D;
	[Export] private RayCast3D raycast;

	private Vector3 Velocity = Vector3.Zero;
	private float timeAlive = 0f;
	private Vector3 direction = Vector3.Zero;

	private AmmoTrait ammoData;
	private int damage = 0;
	private float gravity = -9.8f;


	public void Initialize(AmmoTrait ammoData, Vector3 initialPosition, Vector3 direction, int damage)
	{
		this.meshInstance3D.Mesh = ammoData.ProjectileMesh;
		this.ammoData = ammoData;
		GlobalPosition = initialPosition;
		this.direction = direction.Normalized();
		this.damage = damage;
		Velocity = this.direction * ammoData.InitialSpeed;
		if (Velocity.LengthSquared() > 0)
		{
			LookAt(GlobalPosition + Velocity, Vector3.Up);
		}
		GD.Print("Projectile initialized.");
	}

	public override void _PhysicsProcess(double delta)
	{
		// Increase lifetimer and delete the projectile if it exceeds its lifetime
		timeAlive += (float)delta;
		if (timeAlive >= ammoData.LifeTime)
		{
			QueueFree();
			return;
		}
		// Update the projectile's position based on its velocity and apply gravity
		Velocity.Y += gravity * (float)delta;
		float moveDistance = Velocity.Length() * (float)delta;
		raycast.TargetPosition = raycast.ToLocal(GlobalPosition + Velocity.Normalized() * moveDistance);
		raycast.ForceRaycastUpdate();
		// Check for collisions using the raycast
		if (raycast.IsColliding())
		{
			// Get the collision point and normal from the raycast
			Vector3 collision_point = raycast.GetCollisionPoint();
			Vector3 collision_normal = raycast.GetCollisionNormal();
			// Check if the collider is a Node3D and if it implements the IDestructible interface
            if (raycast.GetCollider() is Node3D collider)
            {
				// Calls the OnHit method if the collider
				// or it's parent is an IDestructible interface
				if (collider is IDestructible hittable)
				{
					hittable.OnHit(damage);
				}
				else if (collider.GetParent() is IDestructible parentHittable)
				{
					parentHittable.OnHit(damage);
				}
				// Spawn the hit effect and remove the projectile
                SpawnHit(collision_point, collision_normal);
                QueueFree();
                return;
            }
		}
		// Update the projectile's position and orientation
		GlobalPosition += Velocity * (float)delta;
		
		if (Velocity.LengthSquared() > 0.0)
		{
			LookAt(GlobalPosition + Velocity, Vector3.Up);
		}
	}
	
	private void SpawnHit(Vector3 position, Vector3 normal)
	{
		if (ammoData == null)
		{
			GD.PrintErr("Ammo data is not assigned.");
			return;
		}
		if (ammoData.ImpactEffectScene == null)
		{
			GD.PrintErr("Impact effect scene is not assigned.");
			return;
		}
		GpuParticles3D impactEffect = ammoData.ImpactEffectScene.Instantiate<GpuParticles3D>();
		impactEffect.Emitting = false;
		if (impactEffect.ProcessMaterial is ParticleProcessMaterial material)
		{
			ParticleProcessMaterial process_material = material.Duplicate() as ParticleProcessMaterial;
			process_material.Direction = normal.Normalized();
			impactEffect.ProcessMaterial = process_material;
		}
		GetTree().CurrentScene.AddChild(impactEffect);
		impactEffect.GlobalPosition = position + normal * 0.005f;
		impactEffect.Emitting = true;
		impactEffect.Finished += impactEffect.QueueFree;
	}
}
