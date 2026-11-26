using Godot;

public partial class Log : Node
{
	public static bool PrintEnabled = true;
	public static Log Instance { get; private set; }


	public override void _EnterTree()
	{
		if (Instance != null && IsInstanceValid(Instance))
		{
			QueueFree();
			return;
		}
		Instance = this;
	}

    public override void _ExitTree()
    {
        if (Instance != this && IsInstanceValid(Instance))
			return;
		Instance = null;
    }

	[System.Diagnostics.Conditional("DEBUG")]
	public static void Print(string log)
	{
		if (Instance != null && PrintEnabled)
			GD.Print(log);
	}
}