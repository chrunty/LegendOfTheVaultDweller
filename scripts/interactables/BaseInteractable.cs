using Godot;
using Godot.Collections;

[GlobalClass]
public partial class BaseInteractable : Node
{
	[Export] public string InteractableName { get; private set; }
	[Export] private Array<ActionPointCog> actionPoints = [];
	[Export] private Array<BaseRig> rigs = [];
	[Export] public bool Disabled { get; private set; }

	private string interactVerb = "Use";
	private string interactKey = "[E]";
	private bool busy = false;


    public override void _Ready()
    {
		UpdateInteractVerb();
		foreach (BaseRig rig in rigs)
		{
			if (rig is DoorRig doorRig)
			{
				doorRig.Connect(DoorRig.SignalName.DoorClosing, Callable.From(OnInteractStarted));
				doorRig.Connect(DoorRig.SignalName.DoorOpening, Callable.From(OnInteractStarted));
				doorRig.Connect(DoorRig.SignalName.DoorClosed, Callable.From(OnInteractFinished));
				doorRig.Connect(DoorRig.SignalName.DoorOpened, Callable.From(OnInteractFinished));
			}
			if (rig is InventoryRig inventoryRig)
			{
				inventoryRig.InventoryName = InteractableName;
				inventoryRig.Init();
			}
		}
		foreach (ActionPointCog point in actionPoints)
		{
			point.Connect(ActionPointCog.SignalName.InteractCalled, Callable.From(TryInteract));
			point.Connect(ActionPointCog.SignalName.CharacterEnteredPoint, Callable.From<ActionPointCog>(ShowPrompt));
			point.OverridePrompt(interactVerb, InteractableName, interactKey);
		}
    }

	private void TryInteract()
	{
		if (busy)
			return;

		DoorRig door = GetRig<DoorRig>();
		door?.Action();

		InventoryRig inventory = GetRig<InventoryRig>();
		if (inventory != null)
		{
			if (inventory.IsOpen)
				inventory.CloseInventory();
			else
				inventory.OpenInventory();
		}
	}

	private void ShowPrompt(ActionPointCog point)
	{
		if (busy)
		{
			point.UpdateVisibility(false);
			return;
		}
		point.OverridePrompt(interactVerb, InteractableName, interactKey);
		point.UpdateVisibility(true);
	}

	public R GetRig<R>() where R : BaseRig
	{
		foreach (var rig in rigs)
		{
			if (rig is R match)
				return match;
		}
		return null;
	}

	private void UpdateInteractVerb()
	{
		string verb = interactVerb;
		DoorRig door = GetRig<DoorRig>();
		if (door != null)
        {
            if (door.Open)
				verb = "Close";
			else
				verb = "Open";
		}
		interactVerb = verb;
	}

	private void OnInteractStarted()
	{
		busy = true;
		foreach (ActionPointCog point in actionPoints)
		{
			if (point.HasBodiesAtPoint)
				point.UpdateVisibility(false);
		}
	}

	private void OnInteractFinished()
	{
		busy = false;
		UpdateInteractVerb();
		foreach (ActionPointCog point in actionPoints)
		{
			point.OverridePrompt(interactVerb, InteractableName, interactKey);
			if (point.HasBodiesAtPoint)
				point.UpdateVisibility(true);
		}
	}
}
