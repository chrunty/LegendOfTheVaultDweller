using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/brain.svg")]
public partial class BrainCog : BaseCog
{
	public float Yaw { get; protected set; }
	public float Pitch { get; protected set; }
	protected CharacterController Body { get; private set; }

	public virtual void Init(CharacterController body)
	{
		Body = body;
		Yaw = body.Rotation.Y;
	}

	// Called from the body's _Process, so mouse look stays smooth at high frame rates.
	public virtual void UpdateLook(double delta) { }

	// Called from the body's _PhysicsProcess.
	public virtual CharacterIntent UpdateIntent(double delta) => default;
}
