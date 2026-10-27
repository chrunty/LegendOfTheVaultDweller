using Godot;

public interface IWeapon
{
	public void Fire(Vector3 target);
	public void Reload(int qty);
	public void Aim(Vector3 target);
}
