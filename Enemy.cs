using Godot;
using System;
using System.Collections.Generic;
using System.Numerics;

public partial class Enemy : Node2D
{
	[Export] public Start Map;
	[Export] public Vector2I GridPosition = new Vector2I(8, 8);
	[Export] public int TileSize = 64;
	[Export] public int Health = 3;

	public override void _Ready()
	{
		SnapToGrid();
	}

	private static readonly Vector2I[] Directions = new Vector2I[]
	{
		Vector2I.Left,
		Vector2I.Right,
		Vector2I.Up,
		Vector2I.Down
	};

	private List<Vector2I> GetAdjacentCells(Vector2I currentPos)
	{
		var neighbors = new List<Vector2I>();
		foreach (var dir in Directions)
		{
			neighbors.Add(currentPos + dir);
		}
		return neighbors;
	}

	public void TakeDamage(int damage)
	{
		if (Health <= 0)
			return;

		Health -= damage;

		if (Health <= 0)
		{
			GD.Print("Enemy has been defeated!");
			var runState = Map.GetRunState();
			runState.EnemiesDefeated++;
			QueueFree();
		}
	}

	public void Act()
	{
		if (Health <= 0 || IsQueuedForDeletion())
			return;

		if (Map == null)
		{
			GD.PrintErr("Map reference is not set on Enemy.");
			return;
		}

		Player player = Map.GetNode<Player>("Player");
		Vector2I playerPos = player.GridPosition;

		if (GetAdjacentCells(GridPosition).Contains(playerPos))
		{
			GD.Print("Enemy attacks the player!");
			player.TakeDamage(1);
			return;
		}

		Vector2I step = GetStepToward(playerPos);

		if (step == Vector2I.Zero)
			return;

		Vector2I targetCell = GridPosition + step;
		
		GridPosition = targetCell;
		SnapToGrid();
	}

	private Vector2I GetStepToward(Vector2I target)
	{
		Vector2I delta = target - GridPosition;

		if (delta == Vector2I.Zero)
			return Vector2I.Zero;

		Vector2I horizontalStep = new Vector2I(Math.Sign(delta.X), 0);
		Vector2I verticalStep = new Vector2I(0, Math.Sign(delta.Y));

		Vector2I primaryStep;
		Vector2I secondaryStep;

		if (Math.Abs(delta.X) >= Math.Abs(delta.Y))
		{
			primaryStep = horizontalStep;
			secondaryStep = verticalStep;
		}
		else
		{
			primaryStep = verticalStep;
			secondaryStep = horizontalStep;
		}

		if (CanMove(primaryStep, target))
			return primaryStep;

		if (CanMove(secondaryStep, target))
			return secondaryStep;

		return Vector2I.Zero;
	}

	private bool CanMove(Vector2I step, Vector2I playerPos)
	{
		if (step == Vector2I.Zero)
			return false;

		Vector2I targetCell = GridPosition + step;

		if (targetCell == playerPos)
			return true;
			
		return Map.IsWalkable(targetCell);
	}

	private void SnapToGrid()
	{
		Position = new Godot.Vector2(
			GridPosition.X * TileSize + TileSize / 2f,
			GridPosition.Y * TileSize + TileSize / 2f
		);
	}

	public override void _ExitTree()
	{
		if (Map != null)
		{
			Map.QueueDebugOverlayRefresh();
		}
	}

}
