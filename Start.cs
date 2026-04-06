using Godot;
using System;

public partial class Start : Node2D
{
	[Export] public TileMapLayer Floor;
	[Export] public TileMapLayer Obstacles;
	[Export] public Vector2I PlayerSpawnCell;
	[Export] public Vector2I ExitCell;
	[Export] public string NextLevelPath = "";
	private Label debugLabel;
	private Label floorLabel;
	private Label roundLabel;
	private Label healthLabel;
	private Label damageLabel;
	private Label enemiesDefeatedLabel;
	private Label totalDamageLabel;
	private Label logLabel;
	private bool isTransitioning = false;
	private int? lastAttackedEnemyHealth;

	bool waitingForPlayerInput = true;
	int roundNumber = 1;

	public override void _Ready()
	{
		var runState = GetRunState();
		var player = GetPlayer();

		floorLabel = GetNode<Label>("UI/RootUI/LeftPanel/LeftVBox/FloorLabel");
		roundLabel = GetNode<Label>("UI/RootUI/LeftPanel/LeftVBox/RoundLabel");
		healthLabel = GetNode<Label>("UI/RootUI/LeftPanel/LeftVBox/HealthLabel");
		damageLabel = GetNode<Label>("UI/RootUI/LeftPanel/LeftVBox/DamageLabel");
		enemiesDefeatedLabel = GetNode<Label>("UI/RootUI/LeftPanel/LeftVBox/EnemiesDefeatedLabel");
		totalDamageLabel = GetNode<Label>("UI/RootUI/LeftPanel/LeftVBox/TotalDamageLabel");
		logLabel = GetNode<Label>("UI/RootUI/RightPanel/RightVBox/LogLabel");
		debugLabel = GetNode<Label>("UI/RootUI/DebugLabel");

		player.GridPosition = PlayerSpawnCell;
		player.SnapToGrid();
		player.Health = runState.PlayerHealth;

		GD.Print($"Start scene ready: {SceneFilePath}");
		UpdateDebugOverlay();
	}


	// PLAYER ACTIONS
	public bool CanPlayerAct()
	{
		return waitingForPlayerInput;
	}

	public void OnPlayerActed()
	{
		if (!waitingForPlayerInput)
			return;

		waitingForPlayerInput = false;
		ResolveEnemyActions();
		UpdateDebugOverlay();
		FinishRound();
	}

	public void OnPlayerReachedExit()
	{
		var player = GetPlayer();
		var runState = GetRunState();

		if (isTransitioning)
			return;

		if (string.IsNullOrEmpty(NextLevelPath))
		{
			GD.Print("No next level path set. Cannot advance.");
			return;
		}

		runState.FloorNumber++;
		runState.PlayerHealth = player.Health;
		runState.PlayerDamage = player.Damage;

		isTransitioning = true;
		waitingForPlayerInput = false;

		CallDeferred(nameof(LoadNextLevel));
	}

	// ENEMY ACTIONS
	public void ResolveEnemyActions()
	{
		var enemies = GetTree().GetNodesInGroup("Enemies");

		foreach (Enemy enemy in enemies)
		{
			GD.Print($"Enemy at {enemy.GridPosition} is taking its turn.");
			enemy.Act();
		}

	}

	// MAP LOGIC
	public void FinishRound()
	{
		GD.Print($"Round {roundNumber} complete.");
		roundNumber++;
		waitingForPlayerInput = true;
		UpdateDebugOverlay();
	}

	public bool IsTerrainWalkable(Vector2I cell)
	{
		//bounds check first
		Rect2I used = Floor.GetUsedRect();
		if (!used.HasPoint(cell))
			return false;

		// Obstacle check second
		if (Obstacles.GetCellSourceId(cell) != -1)
			return false;

		// Floor check
		if (Floor.GetCellSourceId(cell) == -1)
			return false;

		return true;
	}

	public bool IsOccupied(Vector2I cell)
	{
		foreach (Player player in GetTree().GetNodesInGroup("Players"))
		{
			if (player.GridPosition == cell)
				return true;
		}

		foreach (Enemy enemy in GetTree().GetNodesInGroup("Enemies"))
		{
			if (enemy.GridPosition == cell)
				return true;
		}

		return false;
	}

	public bool IsWalkable(Vector2I cell)
	{
		return IsTerrainWalkable(cell) && !IsOccupied(cell);
	}

	// HELPER METHODS
	public Enemy GetEnemyAtCell(Vector2I cell)
	{
		foreach (Enemy e in GetTree().GetNodesInGroup("Enemies"))
		{
			if (e.GridPosition == cell)
			{
				return e;
			}
		}
		return null;
	}

	public void SetLastAttackedEnemyDebug(int health)
	{
		lastAttackedEnemyHealth = health;
		UpdateDebugOverlay();
	}

	public RunState GetRunState()
	{
		return GetNode<RunState>("/root/RunState");
	}

	private Player GetPlayer()
	{
		return GetNode<Player>("Player");
	}

	private void LoadNextLevel()
	{
		// This method is called deferred to ensure the current frame finishes before changing scenes
		var error = GetTree().ChangeSceneToFile(NextLevelPath);
		if (error != Error.Ok)
		{
			GD.PrintErr($"Failed to load next level at path: {NextLevelPath}. Error: {error}");
			isTransitioning = false;
			waitingForPlayerInput = true;
		}
	}

	public void UpdateDebugOverlay()
	{
		Player player = GetPlayer();
		RunState runState = GetRunState();
		int enemyCount = GetTree().GetNodesInGroup("Enemies").Count;

		string lastEnemyHealthText;

		if (!lastAttackedEnemyHealth.HasValue)
			lastEnemyHealthText = "N/A";
		else if (lastAttackedEnemyHealth.Value <= 0)
			lastEnemyHealthText = "Defeated";
		else
			lastEnemyHealthText = lastAttackedEnemyHealth.Value.ToString();

		//UI Update
		floorLabel.Text = $"Floor: {runState.FloorNumber}";
		healthLabel.Text = $"Health: {player.Health}";
		damageLabel.Text = $"Damage: {player.Damage}";
		enemiesDefeatedLabel.Text = $"Enemies Defeated: {runState.EnemiesDefeated}";
		totalDamageLabel.Text = $"Total Damage Dealt: {runState.TotalDamageDealt}";


		//Debug Overlay Update
		debugLabel.Text =
			$"Floor Number: {runState.FloorNumber}\n" +
			$"Round: {roundNumber}\n" +
			$"Player Position: {player.GridPosition}\n" +
			$"Enemies: {enemyCount}\n" +
			$"Player Health: {player.Health}\n" +
			$"Can Player Act: {CanPlayerAct()}\n" +
			$"Last Attacked Enemy Health: {lastEnemyHealthText}\n" +
			$"Enemies Defeated: {runState.EnemiesDefeated}\n" +
			$"Total Damage Dealt: {runState.TotalDamageDealt}";
	}
	

	public void QueueDebugOverlayRefresh()
	{
		CallDeferred(nameof(UpdateDebugOverlay));
	}
}
