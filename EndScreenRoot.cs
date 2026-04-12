using Godot;

public partial class EndScreenRoot : Control
{
	[Export] public string RestartScenePath = "res://StartMenu.tscn";

	private Button restartButton;
	private Button quitButton;

	public override void _Ready()
	{
		restartButton = GetNode<Button>("MainMargin/CenterBox/MenuVBox/RestartButton");
		quitButton = GetNode<Button>("MainMargin/CenterBox/MenuVBox/QuitButton");

		restartButton.Pressed += OnRestartPressed;
		quitButton.Pressed += OnQuitPressed;
	}

	private void OnRestartPressed()
	{
		var runState = GetNode<RunState>("/root/RunState");
		runState.ResetRun();
		GetTree().ChangeSceneToFile(RestartScenePath);
	}

	private void OnQuitPressed()
	{
		GetTree().Quit();
	}
}
