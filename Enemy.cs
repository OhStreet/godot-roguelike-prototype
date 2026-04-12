using Godot;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;

public partial class Enemy : Node2D
{
	[Export] public Start Map;
	[Export] public Vector2I GridPosition = new Vector2I(8, 8);
	[Export] public int TileSize = 64;
	[Export] public int Health = 3;
	[Export] public int Damage = 1;

	public override void _Ready()
	{
		SnapToGrid();
	}

	public void TakeDamage(int damage)
	{
		if (Health <= 0)
			return;

		Health -= damage;

		if (Health <= 0)
		{
			var runState = Map.GetRunState();
			var player = Map.GetPlayer();

			runState.EnemiesDefeated++;
			RunEffects.OnEnemyKilled(player, runState, Map);
			//QueueFree();
		}
	}
	public async Task PlayDamageFlash()
	{
		var originalScale = Scale;

		Scale = new Godot.Vector2(1.15f, 0.85f);
		await ToSignal(GetTree().CreateTimer(0.06f), "timeout");

		Scale = originalScale;
	}
	public async Task PlayDeathAnimation()
	{
		Tween tween = GetTree().CreateTween();
		tween.TweenProperty(GetNode("Sprite2D"), "modulate", Colors.Red, 1.0f);
		tween.TweenProperty(GetNode("Sprite2D"), "scale", Godot.Vector2.Zero, 1.0f);
	}
	public async Task PlayAttackLunge(Vector2I direction)
	{
		var tween = CreateTween();

		Godot.Vector2 originalPosition = Position;
		Godot.Vector2 targetPosition = originalPosition
			+ new Godot.Vector2(direction.X, direction.Y) * (TileSize / 5f);

		tween.TweenProperty(this, "position", targetPosition, 0.05f)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.Out);

		tween.TweenProperty(this, "position", originalPosition, 0.05f)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.In);

		await ToSignal(tween, Tween.SignalName.Finished);
	}
	public CombatAction BuildAction()
	{
		var player = Map.GetPlayer();

		Vector2I delta = player.GridPosition - GridPosition;

		if (Mathf.Abs(delta.X) + Mathf.Abs(delta.Y) == 1)
		{
			Vector2I direction = new Vector2I(
				Mathf.Clamp(delta.X, -1, 1),
				Mathf.Clamp(delta.Y, -1, 1)
			);

			return new CombatAction
			{
				Type = CombatActionType.Attack,
				Actor = this,
				Direction = direction,
				TargetCell = player.GridPosition,
				TargetPlayer = player,
				Damage = Damage
			};
		}

		Vector2I step = GetStepToward(player.GridPosition);
		Vector2I targetCell = GridPosition + step;

		if (step != Vector2I.Zero && Map.IsTerrainWalkable(targetCell) && !Map.IsOccupied(targetCell))
		{
			return new CombatAction
			{
				Type = CombatActionType.Move,
				Actor = this,
				Direction = step,
				TargetCell = targetCell
			};
		}

		return new CombatAction
		{
			Type = CombatActionType.Skip,
			Actor = this
		};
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

	public void SnapToGrid()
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
			Map.OnEnemyRemoved();
		}
	}

	// Because this looks cleaner than just calling QueueFree()
	public void FinalizeDeath()
	{
		QueueFree();
	}

}
