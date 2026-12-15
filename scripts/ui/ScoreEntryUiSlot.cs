using Godot;

[GlobalClass]
public partial class ScoreEntryUiSlot : PanelContainer
{
	[Export] private Label deathCounter, timeCounter;


	public void Init(float time, int deaths)
	{
		int minutes = (int)(time / 60f);
		int seconds = (int)(time % 60f);

		timeCounter.Text = $"Time:\n{minutes}:{seconds}s";
		deathCounter.Text = "Deaths:\n" + deaths;
	}
}
