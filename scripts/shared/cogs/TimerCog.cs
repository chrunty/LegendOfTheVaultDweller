using Godot;

[GlobalClass]
public partial class TimerCog : BaseCog
{
    private Timer timer = null;

    [Signal] public delegate void TimerTimeoutEventHandler();


    public override void _Ready()
    {
        timer = new Timer();
        timer.OneShot = true;
        AddChild(timer);
        timer.Timeout += OnTimerTimeout;
    }

    public void StartTimer(float timerLength) => timer.Start(timerLength);
    public void StopTimer() => timer.Stop();

    private void OnTimerTimeout() => EmitSignal(SignalName.TimerTimeout);
}