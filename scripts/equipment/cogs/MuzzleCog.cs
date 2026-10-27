using Godot;

[GlobalClass]
public partial class MuzzleCog : Marker3D
{
	public void FireProjectile(AmmoTrait ammoType, Vector3 targetPosition, int damage)
	{
		Projectile projectile = ammoType.ProjectileScene.Instantiate<Projectile>();
		GetTree().CurrentScene.AddChild(projectile);
		Vector3 direction = (targetPosition - GlobalPosition).Normalized();
		projectile.Initialize(ammoType, GlobalPosition, direction, damage);
	}
}
