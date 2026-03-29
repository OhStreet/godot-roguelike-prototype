using Godot;
using System;

public partial class Player : Node2D
{
	[Export] public Start Map;
	[Export] public Vector2I GridPosition = new Vector2I(1, 1);
	[Export] public int TileSize = 64;

	public override void _Ready()
	{
		SnapToGrid();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		Vector2I direction = Vector2I.Zero;

		if (@event.IsActionPressed("MoveLeft"))
			direction = Vector2I.Left;
		else if (@event.IsActionPressed("MoveRight"))
			direction = Vector2I.Right;
		else if (@event.IsActionPressed("MoveUp"))
			direction = Vector2I.Up;
		else if (@event.IsActionPressed("MoveDown"))
			direction = Vector2I.Down;
		else if (@event.IsActionPressed("SkipTurn"))
		{
			if (TrySkipTurn(@event))
				return;
		}
		if (direction != Vector2I.Zero)
			TryMove(direction);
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
		Vector2I targetCell = GridPosition + direction;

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

		if (Map.IsWalkable(targetCell))
		{
			GridPosition = targetCell;
			SnapToGrid();
			Map.OnPlayerActed();
		}
	}

	private void SnapToGrid()
	{
		Position = new Vector2(
			GridPosition.X * TileSize + TileSize / 2f,
			GridPosition.Y * TileSize + TileSize / 2f
		);
	}

}
