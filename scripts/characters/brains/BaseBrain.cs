using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/brain.svg")]
public partial class BaseBrain : Node
{
	public float Yaw { get; protected set; }
	public float Pitch { get; protected set; }
	public CharacterController Body { get; private set; }


	public virtual void Init(CharacterController body)
	{
		Body = body;
		Yaw = body.Rotation.Y;
	}

	public virtual void Tick(double delta) { }
	public virtual void UpdateLook(double delta) { }
	public virtual CharacterIntent UpdateIntent(double delta) => default;
}
