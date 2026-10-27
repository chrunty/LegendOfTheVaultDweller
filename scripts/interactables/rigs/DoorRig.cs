using System.Threading.Tasks;
using Godot;
using Godot.Collections;

[GlobalClass, Icon("res://addons/at-icons/node3d/door.svg")]
public partial class DoorRig : BaseRig
{
	[Export] public bool Open { get; private set; } = false;
    [Export] public bool Locked { get; private set; } = false;
    [Export] private AnimationCog doorAnimation = null;
    [Export] private AnimationCog handleAnimation = null;
    [Export] private Array<AnimationCog> connectedLights = [];
    [Export] private TimerCog autoCloseTimer = null;
    [Export] private float autoCloseTime = 5f;
    [Export] private SceneChangeCog sceneChange = null;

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
        if (Open)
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
            if (Open == false)
                OpenDoor();
        }
        if (Open == true)
            CloseDoor();
    }

    private async void OpenDoor()
    {
        EmitSignal(SignalName.DoorOpening);
        handleAnimation?.PlayAnimation(openAnimation);
        ToggleConnectedLights(true);
        if (doorAnimation != null)
        {
            doorAnimation.PlayAnimation(openAnimation);
            await ToSignal(doorAnimation, AnimationCog.SignalName.AnimationFinished);
        }
        autoCloseTimer?.StartTimer(autoCloseTime);
        Open = true;
        EmitSignal(SignalName.DoorOpened);
    }

    private async void CloseDoor()
    {
        EmitSignal(SignalName.DoorClosing);
        handleAnimation?.PlayAnimation(openAnimation, true);
        if (doorAnimation != null)
        {
            doorAnimation.PlayAnimation(openAnimation, true);
            await ToSignal(doorAnimation, AnimationCog.SignalName.AnimationFinished);
        }
        Open = false;
        EmitSignal(SignalName.DoorClosed);
        ToggleConnectedLights(false);
    }

    private void OnTimerTimeout()
    {
        if (Open)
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