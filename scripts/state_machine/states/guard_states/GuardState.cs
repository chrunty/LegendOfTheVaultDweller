using Godot;

[GlobalClass]
public partial class GuardState : State
{
	public CharacterController Character;
	public AiBrain Brain;

	protected Node3D Target => Brain.Target;
	protected bool CanCommunicate => Brain.CanCommunicate;


	public override void Init(Node3D owner)
	{
		base.Init(owner);

		Character = owner as CharacterController;
		Brain = Character.Brain as AiBrain;
	}
}