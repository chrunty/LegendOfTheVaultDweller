using Godot;

[GlobalClass]
public partial class Corpse : Node3D
{
	private static readonly string[] poses = ["DeathPose01", "DeathPose02"];
	[Export(PropertyHint.Range, "0,1,1")] private int pose = 0;
	[Export] private AnimationPlayer poser;
	

	public override void _Ready()
	{
		poser.CurrentAnimation = poses[pose];
		poser.Play();
	}
}
