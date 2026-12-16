using Godot;
using Godot.Collections;

[GlobalClass, Icon("res://addons/at-icons/node3d/push_button.svg")]
public partial class ActionPointCog : Area3D, ICog, IInteractable
{
	[Export] private Label3D promptLabel = null; 

	private Array<CharacterController> bodiesAtPoint = [];
	public bool HasBodiesAtPoint => bodiesAtPoint.Count > 0;

	public BaseInteractable Parent { get; private set; }

	[Signal] public delegate void InteractCalledEventHandler();
	[Signal] public delegate void CharacterEnteredPointEventHandler(ActionPointCog point);


    public  void Init(BaseInteractable parent)
    {
        promptLabel.Visible = false;
		Parent = parent;
    }

	public void TryInteract(CharacterController character)
	{
		EmitSignal(SignalName.InteractCalled);
	}
	
	public void OverridePrompt(string verb, string name, string key)
	{
		promptLabel.Text = verb + "\n" + name + "\n" + key;
	}
	public void UpdateVisibility(bool isVisible)
	{
		promptLabel.Visible = isVisible;
	}

	public void _OnAreaEnteredPoint(Area3D area)
	{
		if (area.Owner is CharacterController character)
        {
            bodiesAtPoint.Add(character);
			promptLabel.Visible = true;
			EmitSignal(SignalName.CharacterEnteredPoint, this);
		}
	}

	public void _OnAreaExitedPoint(Area3D area)
	{
		if (area.Owner is CharacterController character)
			bodiesAtPoint.Remove(character);
		if (!HasBodiesAtPoint)
			promptLabel.Visible = false;
	}
}