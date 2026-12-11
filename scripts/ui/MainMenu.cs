using Godot;

[GlobalClass]
public partial class MainMenu : Control
{
	[Export] private Button startBtn, highscoreBtn, backBtn, quitBtn;
	[Export] private Control startBtnNode;
	[Export] private Panel highscorePanel;

	private bool gameStarted = false;

    public override void _Ready()
    {
        startBtn.Pressed += OnStartBtnPressed;
        highscoreBtn.Pressed += OnHighscoreBtnPressed;
		backBtn.Pressed += OnBackBtnPressed;
        quitBtn.Pressed += OnQuitBtnPressed;

		CallDeferred(nameof(ConnectSignals));
		CallDeferred(nameof(OnOpenMainMenu));
	}

	private void ConnectSignals()
	{
		EventBus.Instance.OpenMainMenu += OnOpenMainMenu;
		EventBus.Instance.CloseUi += OnCloseUi;
	}

	private void OnOpenMainMenu()
	{
		EventBus.Instance.EmitSignal(EventBus.SignalName.FreezePlayer);
		EventBus.Instance.EmitSignal(EventBus.SignalName.EnterUiMode);

		if (gameStarted)
			startBtnNode.Visible = false;
		OnBackBtnPressed();
		Visible = true;
	}

	private void OnStartBtnPressed()
	{
		gameStarted = true;
		CloseMenu();
	}

	private void OnCloseUi()
	{
		if (!gameStarted || !Visible)
			return;
		CloseMenu();
	}

	private void CloseMenu()
	{
		EventBus.Instance.EmitSignal(EventBus.SignalName.ExitUiMode);
		EventBus.Instance.EmitSignal(EventBus.SignalName.UnfreezePlayer);
		Visible = false;
	}

	private void OnHighscoreBtnPressed() => highscorePanel.Visible = true;
	private void OnBackBtnPressed() => highscorePanel.Visible = false;
	private void OnQuitBtnPressed() => GetTree().Quit();

}
