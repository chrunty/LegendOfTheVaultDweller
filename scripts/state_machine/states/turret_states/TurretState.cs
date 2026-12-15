using Godot;

[GlobalClass]
public partial class TurretState : State
{
	public CharacterController Character;
	public AiBrain Brain;

	public float StartingRotationY;

	protected Node3D Target => Brain.Target;


	public override void Init(Node3D owner)
	{
		base.Init(owner);

		Character = owner as CharacterController;
		if (Character == null)
		{
			GD.PushError($"{Name}: owner '{owner?.Name}' is {owner?.GetType().Name ?? "null"}, not a CharacterController.");
			return;
		}

		Brain = Character.Brain as AiBrain;
		if (Brain == null)
		{
			GD.PushError($"{Name}: '{owner.Name}' has no AiBrain (Brain is {Character.Brain?.GetType().Name ?? "null"}).");
			return;
		}

		StartingRotationY = Character.Rotation.Y;
		Brain.SetYaw(StartingRotationY);
		Brain.CanMove = false;
	}
}
