using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class MainMenu : Control
{
	[Export] private Button startBtn, highscoreBtn, clearScoreboardBtn, backBtn, quitBtn;
	[Export] private Control startBtnNode;
	[Export] private Panel highscorePanel;
	[Export] private VBoxContainer highscoreSlotContainer;
	[Export] private PackedScene highscoreUiSlot; 

	public bool GameInProgress { get; set; } = false;
	private List<ScoreEntry> scores = [];

    public override void _Ready()
    {
        startBtn.Pressed += OnStartBtnPressed;
        highscoreBtn.Pressed += OnHighscoreBtnPressed;
		clearScoreboardBtn.Pressed += OnClearScoreboardBtnPressed;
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
        ScoreEntry score = new()
        {
            Deaths = deaths,
            TimeSeconds = time
        };
        scores.Add(score);
		SaveManager.Save(scores);
	}

	private void OnClearScoreboardBtnPressed()
	{
		ClearScoreboardUi();

		scores.Clear();
		SaveManager.Save(scores);
	}

	private void OnHighscoreBtnPressed()
	{
		ClearScoreboardUi();

		scores = SaveManager.Load();
		foreach (ScoreEntry score in scores)
		{
			ScoreEntryUiSlot slot = highscoreUiSlot.Instantiate<ScoreEntryUiSlot>();
			highscoreSlotContainer.AddChild(slot);
			slot.Init((float)score.TimeSeconds, score.Deaths);
		}

		highscorePanel.Visible = true;
	}

	private void ClearScoreboardUi()
	{
		var slots = highscoreSlotContainer.GetChildren();
		foreach (Node slot in slots)
		{
			slot.QueueFree();
		}
	}

	private void OnBackBtnPressed() => highscorePanel.Visible = false;
	private void OnQuitBtnPressed() => GetTree().Quit();
}
