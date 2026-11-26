using Godot;
// What a character wants to do this physics tick. Brains fill it in; the body carries it out.
public struct CharacterIntent
{
	public Vector3 MoveDirection; // World space, length 0..1.
	public bool Sprint;
	public bool Jump;
	public bool Crouch;
	public bool Interact;
	public bool Attack;
	public bool Aim;
	public bool Reload;
	public bool Holster;
	public bool UseOffhand;
	public bool Inventory;
	public bool CloseUi;
}