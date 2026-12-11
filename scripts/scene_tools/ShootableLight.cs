using Godot;

[GlobalClass]
public partial class ShootableLight : Node3D, IDestructible
{
	[Export] private Node3D[] lights;
	[Export] private int hitCount = 2;
	[Export] private bool startDisabled = false;


    public override void _Ready()
    {
		if (startDisabled)
			DisableLights();
    }

	public void OnHit(int dmg)
	{
		hitCount --;
		if (hitCount <= 0)
			DisableLights();
	}

	private void DisableLights()
	{
		foreach (Node3D light in lights)
			light.Visible = false;
	}
}
