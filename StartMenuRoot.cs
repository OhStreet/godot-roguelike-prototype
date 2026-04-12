using Godot;

public partial class StartMenuRoot : Control
{
	[Export] public string StartScenePath = "res://start.tscn";

	private Button playButton;
	private Button quitButton;

	public override void _Ready()
	{
		playButton = GetNode<Button>("MainMargin/CenterBox/MenuVBox/PlayButton");
		quitButton = GetNode<Button>("MainMargin/CenterBox/MenuVBox/QuitButton");

		playButton.Pressed += OnPlayButtonPressed;
		quitButton.Pressed += OnQuitButtonPressed;
	}

	private void OnPlayButtonPressed()
	{
		GetTree().ChangeSceneToFile(StartScenePath);
	}

	private void OnQuitButtonPressed()
	{
		GetTree().Quit();
	}
}
