using Godot;
using Godot.Collections;

[GlobalClass]
public partial class BaseInteractable : Node3D
{
	[Export] public string InteractableName { get; private set; }
	[Export] private Array<ActionPointCog> actionPoints = [];
	[Export] private Array<BaseRig> rigs = [];
	[Export] private AudioStreamPlayer3D sfx;
	[Export] private bool disabled;
	[Export] private bool singleUse = false;

	private string interactVerb = "Use";
	private string interactKey = "[E]";
	private bool busy = false;
	private bool used = false;

	[Signal] public delegate void InteractedEventHandler();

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
				inventoryRig.Init(InteractableName);
		}
		foreach (ActionPointCog point in actionPoints)
		{
			point.Init(this);
			point.Connect(ActionPointCog.SignalName.InteractCalled, Callable.From(Interact));
			point.Connect(ActionPointCog.SignalName.CharacterEnteredPoint, Callable.From<ActionPointCog>(ShowPrompt));
			point.OverridePrompt(interactVerb, InteractableName, interactKey);
		}

		EventBus.Instance.GameWon += ResetItem;
    }

	private void Interact()
	{
		if (busy || disabled || (singleUse && used))
			return;

		used = true;
		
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

		sfx?.Play();

		RefreshPrompts();
		EmitSignal(SignalName.Interacted);
	}

	private void RefreshPrompts()
	{
		foreach (ActionPointCog point in actionPoints)
		{
			if (singleUse && used)
				point.OverridePrompt("Used", "", "");
			else
				point.OverridePrompt(interactVerb, InteractableName, interactKey);
			
			DoorRig rig = GetRig<DoorRig>();
			if (rig != null && rig.Locked)
				point.OverridePrompt("Locked", "", "");
		}
	}

	private void ShowPrompt(ActionPointCog point)
	{
		if (busy || disabled)
		{
			point.UpdateVisibility(false);
			return;
		}
		
		RefreshPrompts();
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
            if (door.DoorState == DoorRig.DoorStates.Open)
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

	private void ResetItem()
	{
		used = false;
	}
}
