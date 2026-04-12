using Godot;
using System;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

public partial class Player : Node2D
{
	[Export] public Start Map;
	[Export] public Vector2I GridPosition = new Vector2I(1, 1);
	[Export] public int TileSize = 64;
	[Export] public int Health = 5;
	[Export] public int MaxHealth = 5;
	[Export] public int Damage = 1;

	public bool NextAttackBuffed = false;

	public override void _Ready()
	{
		SnapToGrid();
	}

	// INPUT HANDLING
	public override async void _UnhandledInput(InputEvent @event)
	{
		if (!Map.CanPlayerAct())
			return;

		CombatAction action = null;

		if (@event.IsActionPressed("MoveUp"))
			action = BuildAction(Vector2I.Up);
		else if (@event.IsActionPressed("MoveDown"))
			action = BuildAction(Vector2I.Down);
		else if (@event.IsActionPressed("MoveLeft"))
			action = BuildAction(Vector2I.Left);
		else if (@event.IsActionPressed("MoveRight"))
			action = BuildAction(Vector2I.Right);
		else if (@event.IsActionPressed("SkipTurn"))
			action = BuildSkipAction();

		if (action != null)
			await Map.ExecutePlayerActionAsync(action);
	}

	// PLAYER ACTIONS
	public void TakeDamage(int damage)
	{
		if (Health <= 0)
			return;
			
		Health -= damage;
		if (Health <= 0)
		{
			GetTree().ChangeSceneToFile("res://GameOver.tscn");
			return;
		}

		RunEffects.SyncPlayerStats(this, Map.GetRunState());
		Map.UpdateDebugOverlay();
	}

	public CombatAction BuildAction(Vector2I direction)
	{
		Vector2I targetCell = GridPosition + direction;

		if (!Map.IsTerrainWalkable(targetCell))
			return null;

		Enemy enemy = Map.GetEnemyAtCell(targetCell);
		if (enemy != null)
		{
			return new CombatAction
			{
				Type = CombatActionType.Attack,
				Actor = this,
				Direction = direction,
				TargetCell = targetCell,
				TargetEnemy = enemy,
				Damage = RunEffects.GetEffectiveDamage(this, Map.GetRunState())
			};
		}

		if (!Map.IsOccupied(targetCell))
		{
			return new CombatAction
			{
				Type = CombatActionType.Move,
				Actor = this,
				Direction = direction,
				TargetCell = targetCell
			};
		}

		return null;
	}
	
	public CombatAction BuildSkipAction()
	{
		return new CombatAction
		{
			Type = CombatActionType.Skip,
			Actor = this
		};
	}

	public void SnapToGrid()
	{
		Position = new Godot.Vector2(
			GridPosition.X * TileSize + TileSize / 2f,
			GridPosition.Y * TileSize + TileSize / 2f
		);
	}

	public async Task PlayAttackLunge(Vector2I direction)
	{
		var tween = CreateTween();

		Godot.Vector2 originalPosition = Position;
		Godot.Vector2 targetPosition = originalPosition
			+ new Godot.Vector2(direction.X, direction.Y) * (TileSize / 4f);

		tween.TweenProperty(this, "position", targetPosition, 0.06f)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.Out);

		tween.TweenProperty(this, "position", originalPosition, 0.06f)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.In);

		await ToSignal(tween, Tween.SignalName.Finished);
	}
	public async Task PlayHitReaction()
	{
		var originalScale = Scale;

		Scale = new Godot.Vector2(0.85f, 1.15f);
		await ToSignal(GetTree().CreateTimer(0.06f), "timeout");

		Scale = originalScale;
	}

}
