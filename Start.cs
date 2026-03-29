using Godot;
using System;

public partial class Start : Node2D
{
	[Export] public TileMapLayer Floor;
	[Export] public TileMapLayer Obstacles;

	bool waitingForPlayerInput = true;
	int roundNumber = 1;

	public bool CanPlayerAct()
	{
		return waitingForPlayerInput;
	}

	public void OnPlayerActed()
	{
		if (!waitingForPlayerInput)
			return;

		waitingForPlayerInput = false;
		GD.Print($"Player acted in round {roundNumber}.");

		ResolveEnemyActions();
		FinishRound();
	}

	public void ResolveEnemyActions()
	{
		GD.Print($"Resolving enemy actions for round {roundNumber}...");
		var enemies = GetTree().GetNodesInGroup("Enemies");
		GD.Print($"Found {enemies.Count} enemies to act.");

		foreach (Enemy enemy in enemies)
		{
			GD.Print($"Enemy at {enemy.GridPosition} is taking its turn.");
			enemy.Act();
		}

	}

	public void FinishRound()
	{
		GD.Print($"Round {roundNumber} complete.");
		roundNumber++;
		waitingForPlayerInput = true;
		GD.Print($"Waiting for player input for round {roundNumber}...");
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
}
