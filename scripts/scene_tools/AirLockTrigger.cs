using Godot;

[GlobalClass]
public partial class AirLockTrigger : Area3D
{
	[Export] private BaseInteractable innerDoor, outerDoor;
	[Export] private AnimationCog alarmLight;
	[Export] private CpuParticles3D smokeEffect;
	[Export] private AudioStreamPlayer3D[] soundEffects = [];
    [Export] private string requiredGroup = "Player";
	[Export] private float timeLength = 8f;

	private DoorRig _innerDoor, _outerDoor;
    private string spinAnimation = "Spin";
	private bool triggered;


    public override void _Ready()
    {
		if (innerDoor == null || outerDoor == null)
			return;

        _innerDoor = innerDoor.GetRig<DoorRig>();
		_outerDoor = outerDoor.GetRig<DoorRig>();

        BodyEntered += OnBodyEntered;
		_outerDoor.DoorClosed += OnOuterDoorClosed;
    }
	
    private void OnBodyEntered(Node3D body)
    {
		if (_innerDoor == null || _outerDoor == null)
			return;

        if (!body.IsInGroup(requiredGroup) || triggered)
			return;
		
		if (_outerDoor.DoorState == DoorRig.DoorStates.Open || _outerDoor.DoorState == DoorRig.DoorStates.Opening || _outerDoor.DoorState != DoorRig.DoorStates.Closing)
		{
			_innerDoor.Locked = true;
			_outerDoor.Locked = true;

			if (_outerDoor.DoorState != DoorRig.DoorStates.Closing || _outerDoor.DoorState != DoorRig.DoorStates.Closed)
				_outerDoor.CloseDoor();
			if (_innerDoor.DoorState == DoorRig.DoorStates.Open || _innerDoor.DoorState == DoorRig.DoorStates.Opening)
				_innerDoor.CloseDoor();
			
			triggered = true;
		}
		else if (_innerDoor.DoorState == DoorRig.DoorStates.Open || _innerDoor.DoorState == DoorRig.DoorStates.Opening)
		{
			_innerDoor.CloseDoor();
		}
    }

	private async void OnOuterDoorClosed()
	{
		alarmLight?.ToggleAnimationLoop(spinAnimation, true);
		alarmLight?.ToggleVisibleNodes(true);
		alarmLight?.PlayAnimation(spinAnimation);

		if (smokeEffect != null)
			smokeEffect.Emitting = true;
			
		if (soundEffects.Length > 0)
		{
			foreach (AudioStreamPlayer3D sfx in soundEffects)
			{
				sfx.Play();
			}	
		}

		await ToSignal(GetTree().CreateTimer(timeLength), SceneTreeTimer.SignalName.Timeout);

		alarmLight?.ToggleAnimationLoop(spinAnimation, false);
		alarmLight?.ToggleVisibleNodes(false);

		if (smokeEffect != null)
		smokeEffect.Emitting = false;

		_innerDoor?.OpenDoor();
		if (soundEffects.Length > 0)
		{
			foreach (AudioStreamPlayer3D sfx in soundEffects)
			{
				if (sfx.Playing)
					sfx.Playing = false;
			}
		}

		if (_innerDoor != null && _outerDoor != null)
		{
			_innerDoor.Locked = false;
			_outerDoor.Locked = false;
		}

		triggered = false;
	}
}
