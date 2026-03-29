using Godot;
using System;

public partial class Enemy : Node2D
{
	[Export] public Start Map;
	[Export] public Vector2I GridPosition = new Vector2I(8, 8);
	[Export] public int TileSize = 64;

	public override void _Ready()
	{
		SnapToGrid();
	}

	public void Act()
	{
		GD.Print($"Enemy Act() called. Current position: {GridPosition}");
		if (Map == null)
		{
			GD.PrintErr("Map reference is not set on Enemy.");
			return;
		}

		Player player = Map.GetNode<Player>("Player");
		Vector2I playerPos = player.GridPosition;

		Vector2I step = GetStepToward(playerPos);

		if (step == Vector2I.Zero)
			return;

		Vector2I targetCell = GridPosition + step;
		if (targetCell == playerPos)
		{
			GD.Print("Enemy attacks the player!");
			// Here will be logic for damaging the player
			return;
		}

		GD.Print($"Enemy at {GridPosition} moves toward player at {playerPos} with step {step}.");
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
		Position = new Vector2(
			GridPosition.X * TileSize + TileSize / 2f,
			GridPosition.Y * TileSize + TileSize / 2f
		);
	}
}
