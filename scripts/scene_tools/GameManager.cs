using Godot;

[GlobalClass]
public partial class GameManager : Node
{
	[Export] private MainMenu mainMenu;
	[Export] private Marker3D spawn, checkpoint;
	[Export] private CharacterController player;
	[Export] private BaseInteractable overseer;
	[Export] private CharacterController[] turrets;
	[Export] private BaseInteractable[] turretTerminals;
	[Export] private Node3D[] shrooms;
	[Export] private AudioStreamPlayer lossSfx, winSfx;
	[Export] private Control deathScreen;
	[Export] private float deathScreenTime = 2f;
	[Export] private Label timerLabel;
	[Export] private Label deathsLabel;

	private float gameTime = 0f;
	private int deaths = 0;
	private bool gamePaused = false;
	private bool playerCaughtInProgress = false;
	private bool isCheckpointReached = false;


    public override void _Ready()
	{
		EventBus.Instance.GameStarted += OnGameStarted;
		EventBus.Instance.GamePaused += OnGamePaused;
		EventBus.Instance.GameUnpaused += OnGameUnpaused;
		EventBus.Instance.GameWon += OnGameWon;
		EventBus.Instance.PlayerCaught += OnPlayerCaught;
		EventBus.Instance.CheckpointReached += OnCheckpointReached;
		EventBus.Instance.PlayerDied += OnPlayerDied;
		
		deathScreen.Visible = false;

		PickTurretTerminal();

		overseer.Interacted += OnGameWon;
	}

    public override void _PhysicsProcess(double delta)
	{
		if (!gamePaused)
			gameTime += (float)delta;
		
		int minutes = (int)(gameTime / 60f);
		int seconds = (int)(gameTime % 60f);

		timerLabel.Text = $"{minutes}:{seconds:D2}s";

		if (deathsLabel.Text != $"{deaths}")
			deathsLabel.Text = $"{deaths}";
	}

	private void OnGameStarted()
	{
		gameTime = 0f;
		deaths = 0;
		gamePaused = false;
	}

	private void OnGamePaused() => gamePaused = true;
	private void OnGameUnpaused() => gamePaused = false;
	private void OnCheckpointReached() => isCheckpointReached = true;

	private void OnGameWon()
	{
		mainMenu.GameInProgress = false;
		mainMenu.OpenMainMenu();
		gamePaused = true;

		EventBus.Instance.EmitSignal(EventBus.SignalName.SaveToScoreboard, gameTime, deaths);
		gameTime = 0f;
		deaths = 0;
		isCheckpointReached = false;

		winSfx?.Play();
		RespawnPlayer();
	}

	private async void OnPlayerCaught()
	{
		if (playerCaughtInProgress == true)
			return;
		playerCaughtInProgress = true;

		EventBus.Instance.EmitSignal(EventBus.SignalName.FreezePlayer);
		deathScreen.Visible = true;
		gamePaused = true;
		
		deaths ++;

		lossSfx?.Play();
		RespawnPlayer();

		await ToSignal(GetTree().CreateTimer(deathScreenTime), SceneTreeTimer.SignalName.Timeout);
		
		EventBus.Instance.EmitSignal(EventBus.SignalName.UnfreezePlayer);
		deathScreen.Visible = false;
		gamePaused = false;

		playerCaughtInProgress = false;
	}

	private void OnPlayerDied()
	{
		OnPlayerCaught();
		player.Revive();
	}

	private void RespawnPlayer()
	{
		if (isCheckpointReached)
			player.GlobalPosition = checkpoint.GlobalPosition;
		else
			player.GlobalPosition = spawn.GlobalPosition;
	}

	private void PickTurretTerminal()
	{
		foreach (BaseInteractable terminal in turretTerminals)
		{
			terminal.Visible = false;
		}
		foreach (Node3D shroom in shrooms)
		{
			shroom.Visible = false;
		}

		int randInt = GD.RandRange(0, turretTerminals.Length - 1);
		turretTerminals[randInt].Visible = true;
		turretTerminals[randInt].Interacted += OnTurretTerminalInteracted;

		for (int i = 0; i < randInt + 1; i++)
		{
			shrooms[i].Visible = true;
		}

		GD.Print($"Room: {randInt + 1}");
	}

	private void OnTurretTerminalInteracted() => EventBus.Instance.EmitSignal(EventBus.SignalName.TurretsDisabled);
}
