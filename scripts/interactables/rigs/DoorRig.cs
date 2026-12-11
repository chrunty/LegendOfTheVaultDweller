using Godot;
using Godot.Collections;

[GlobalClass, Icon("res://addons/at-icons/node3d/door.svg")]
public partial class DoorRig : BaseRig
{
    public enum DoorStates { Closed, Opening, Open, Closing }

    [ExportCategory("Door Settings")]
    [Export] public DoorStates DoorState = DoorStates.Closed;
    [Export] public bool Locked = false;
    [Export] private SceneChangeCog sceneChange = null;

    [ExportGroup("Animations")] 
    [Export] private AnimationCog doorAnimation = null;
    [Export] private AnimationCog handleAnimation = null;

    [ExportGroup("Auto Close Timer")] 
    [Export] private TimerCog autoCloseTimer = null;
    [Export] private float autoCloseTime = 5f;

    [ExportGroup("Connected Annimated Lights")] 
    [Export] private Array<AnimationCog> connectedLights = [];
    
    [ExportGroup("Sfx")] 
	[Export] private AudioStreamPlayer3D[] soundEffects = [];
    [Export] private bool isOneTimeSound = false;

    private string openAnimation = "Open";
    private string spinAnimation = "Spin";


    [Signal] public delegate void DoorOpenedEventHandler();
    [Signal] public delegate void DoorOpeningEventHandler();
    [Signal] public delegate void DoorClosedEventHandler();
    [Signal] public delegate void DoorClosingEventHandler();


    public override void _Ready()
    {
        if (autoCloseTimer != null)
            autoCloseTimer.TimerTimeout += OnTimerTimeout;
        if (DoorState == DoorStates.Open)
            OpenDoor();
    }
    
    public void Action()
    {
        if (doorAnimation == null)
            return;
        if (Locked == false)
        {
            if (sceneChange != null)
            {
                sceneChange.LoadScene();
                return;
            }
            if (DoorState != DoorStates.Open)
                OpenDoor();
        }
        if (DoorState == DoorStates.Open)
            CloseDoor();
    }

    public async void OpenDoor()
    {
        DoorState = DoorStates.Opening;
        EmitSignal(SignalName.DoorOpening);
        handleAnimation?.PlayAnimation(openAnimation);
        ToggleConnectedLights(true);
		if (soundEffects.Length > 0)
		{
            foreach (AudioStreamPlayer3D sfx in soundEffects)
            {
                sfx.Play();
            }
        }
        if (doorAnimation != null)
        {
            doorAnimation.PlayAnimation(openAnimation);
            await ToSignal(doorAnimation, AnimationCog.SignalName.AnimationFinished);
        }
        autoCloseTimer?.StartTimer(autoCloseTime);
        DoorState = DoorStates.Open;
        EmitSignal(SignalName.DoorOpened);
    }

    public async void CloseDoor()
    {
        DoorState = DoorStates.Closing;
        EmitSignal(SignalName.DoorClosing);
        handleAnimation?.PlayAnimation(openAnimation, true);
		if (soundEffects.Length > 0 && !isOneTimeSound)
		{
            foreach (AudioStreamPlayer3D sfx in soundEffects)
            {
                if (sfx.Playing)
                    sfx.Playing = false;
                sfx.Play();
            }
        }
        if (doorAnimation != null)
        {
            doorAnimation.PlayAnimation(openAnimation, true);
            await ToSignal(doorAnimation, AnimationCog.SignalName.AnimationFinished);
        }
		if (soundEffects.Length > 0 && isOneTimeSound)
		{
            foreach (AudioStreamPlayer3D sfx in soundEffects)
            {
                if (sfx.Playing)
                    sfx.Playing = false;
            }
        }
        DoorState = DoorStates.Closed;
        EmitSignal(SignalName.DoorClosed);
        ToggleConnectedLights(false);
    }

    private void OnTimerTimeout()
    {
        if (DoorState == DoorStates.Open)
            CloseDoor();
    }

    private void ToggleConnectedLights(bool active)
    {
        if (connectedLights.Count > 0)
        {
            foreach (AnimationCog light in connectedLights)
            {
                if (active)
                    light.PlayAnimation(spinAnimation);
                light.ToggleAnimationLoop(spinAnimation, active);
                light.ToggleVisibleNodes(active);
            }
        }
    }
}