using Godot;
using System;
using System.Numerics;

public partial class Player : Node2D
{
	[Export] public Start Map;
	[Export] public Vector2I GridPosition = new Vector2I(1, 1);
	[Export] public int TileSize = 64;
	[Export] public int Health = 5;
	[Export] public int Damage = 1;

	public override void _Ready()
	{
		SnapToGrid();
	}

	// INPUT HANDLING
	public override void _UnhandledInput(InputEvent @event)
	{
		Vector2I direction = Vector2I.Zero;

		if (@event.IsActionPressed("SkipTurn"))
		{
			if (TrySkipTurn(@event))
				return;
		}
		else if (@event.IsActionPressed("MoveLeft"))
			direction = Vector2I.Left;
		else if (@event.IsActionPressed("MoveRight"))
			direction = Vector2I.Right;
		else if (@event.IsActionPressed("MoveUp"))
			direction = Vector2I.Up;
		else if (@event.IsActionPressed("MoveDown"))
			direction = Vector2I.Down;

		if (direction != Vector2I.Zero)
			TryMove(direction);
	}

	// PLAYER ACTIONS
	public void TakeDamage(int damage)
	{
		if (Health <= 0)
			return;
			
		Health -= damage;
		if (Health <= 0)
		{
			// Here you could add logic to restart the game or show a game over screen
			GetTree().Quit();
			return;
		}
	}

	private bool TrySkipTurn(InputEvent @event)
	{
		if (!@event.IsActionPressed("SkipTurn"))
			return false;

		if (!Map.CanPlayerAct())
		{
			GD.Print("Cannot skip turn: waiting for enemy actions.");
			return true;
		}

		GD.Print("Player skips their turn.");
		Map.OnPlayerActed();
		return true;
	}

	private void TryMove(Vector2I direction)
	{
		if (Map == null)
		{
			GD.PrintErr("Map reference is not set on Player.");
			return;
		}

		if (!Map.CanPlayerAct())
		{
			GD.Print("Cannot move: waiting for enemy actions.");
			return;
		}

		Vector2I targetCell = GridPosition + direction;
		Enemy enemy = Map.GetEnemyAtCell(targetCell);

		if (enemy != null)
		{
			GD.Print("Player attacks the enemy!");

			var runState = Map.GetRunState();
			enemy.TakeDamage(Damage);
			runState.TotalDamageDealt += Damage;

			Map.SetLastAttackedEnemyDebug(enemy.Health);
			Map.OnPlayerActed();
			return;
		}

		if (Map.IsWalkable(targetCell))
		{
			GridPosition = targetCell;
			SnapToGrid();

			if (GridPosition == Map.ExitCell)
			{
				Map.OnPlayerReachedExit();
				return;
			}

			Map.OnPlayerActed();
		}
	}

	public void SnapToGrid()
	{
		Position = new Godot.Vector2(
			GridPosition.X * TileSize + TileSize / 2f,
			GridPosition.Y * TileSize + TileSize / 2f
		);
	}

}
