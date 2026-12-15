using Godot;

[GlobalClass]
public partial class MainMenu : Control
{
	[Export] private Button startBtn, highscoreBtn, backBtn, quitBtn;
	[Export] private Control startBtnNode;
	[Export] private Panel highscorePanel;
	[Export] private VBoxContainer highscoreSlotContainer;
	[Export] private PackedScene highscoreUiSlot; 

	public bool GameInProgress { get; set; } = false;

    public override void _Ready()
    {
        startBtn.Pressed += OnStartBtnPressed;
        highscoreBtn.Pressed += OnHighscoreBtnPressed;
		backBtn.Pressed += OnBackBtnPressed;
        quitBtn.Pressed += OnQuitBtnPressed;

		CallDeferred(nameof(ConnectSignals));
		CallDeferred(nameof(OpenMainMenu));
	}

	private void ConnectSignals()
	{
		EventBus.Instance.OpenMainMenu += OpenMainMenu;
		EventBus.Instance.CloseUi += OnCloseUi;
		EventBus.Instance.SaveToScoreboard += OnSaveToScoreboard;
	}

	public void OpenMainMenu()
	{
		EventBus.Instance.EmitSignal(EventBus.SignalName.FreezePlayer);
		EventBus.Instance.EmitSignal(EventBus.SignalName.EnterUiMode);
		EventBus.Instance.EmitSignal(EventBus.SignalName.GamePaused);

		if (GameInProgress)
			startBtnNode.Visible = false;
		OnBackBtnPressed();
		Visible = true;
	}

	private void OnStartBtnPressed()
	{
		GameInProgress = true;
		CloseMenu();
	}

	private void OnCloseUi()
	{
		if (!GameInProgress || !Visible)
			return;
		CloseMenu();
	}

	public void CloseMenu()
	{
		EventBus.Instance.EmitSignal(EventBus.SignalName.ExitUiMode);
		EventBus.Instance.EmitSignal(EventBus.SignalName.UnfreezePlayer);
		EventBus.Instance.EmitSignal(EventBus.SignalName.GameUnpaused);
		Visible = false;
	}

	private void OnSaveToScoreboard(float time, int deaths)
	{
		ScoreEntryUiSlot slot = highscoreUiSlot.Instantiate<ScoreEntryUiSlot>();
		highscoreSlotContainer.AddChild(slot);
		slot.Init(time, deaths);
	}

	private void OnHighscoreBtnPressed() => highscorePanel.Visible = true;
	private void OnBackBtnPressed() => highscorePanel.Visible = false;
	private void OnQuitBtnPressed() => GetTree().Quit();

}
