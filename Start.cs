using Godot;
using System;
using System.Threading.Tasks;

public partial class Start : Node2D
{
	[Export] public TileMapLayer Floor;
	[Export] public TileMapLayer Obstacles;
	[Export] public Vector2I PlayerSpawnCell;
	[Export] public Vector2I ExitCell;
	[Export] public string NextLevelPath = "";
	[Export] public string RewardScenePath = "res://RewardScene.tscn";
	private Label debugLabel;
	private RichTextLabel boonLabel;
	private RichTextLabel floorLabel;
	private RichTextLabel roundLabel;
	private RichTextLabel healthLabel;
	private RichTextLabel damageLabel;
	private RichTextLabel enemiesDefeatedLabel;
	private RichTextLabel totalDamageLabel;
	private RichTextLabel logRichTextLabel;

	private Button abilityButton1;
	private Button abilityButton2;
	private Button abilityButton3;
	private int ability1Cooldown = 0;
	private int ability2Cooldown = 0;
	private int ability3Cooldown = 0;

	private AudioStreamPlayer sfxPlayerAttack;
	private AudioStreamPlayer sfxEnemyAttack;
	private AudioStreamPlayer sfxEnemyDeath;
	private AudioStreamPlayer sfxFloorClear;
	private AudioStreamPlayer sfxEnemyHit;
	private AudioStreamPlayer sfxPlayerHit;

	private bool allEnemiesDefeated = false;
	private int? lastAttackedEnemyHealth;
	
 
	bool waitingForPlayerInput = true;
	int roundNumber = 1;

	public override void _Ready()
	{
		var runState = GetRunState();
		var player = GetPlayer();

		boonLabel = GetNode<RichTextLabel>("UI/RootUI/LeftPanel/LeftVBox/BoonLabel");
		floorLabel = GetNode<RichTextLabel>("UI/RootUI/LeftPanel/LeftVBox/FloorLabel");
		roundLabel = GetNode<RichTextLabel>("UI/RootUI/LeftPanel/LeftVBox/RoundLabel");
		healthLabel = GetNode<RichTextLabel>("UI/RootUI/LeftPanel/LeftVBox/HealthLabel");
		damageLabel = GetNode<RichTextLabel>("UI/RootUI/LeftPanel/LeftVBox/DamageLabel");
		enemiesDefeatedLabel = GetNode<RichTextLabel>("UI/RootUI/LeftPanel/LeftVBox/EnemiesDefeatedLabel");
		totalDamageLabel = GetNode<RichTextLabel>("UI/RootUI/LeftPanel/LeftVBox/TotalDamageLabel");
		logRichTextLabel = GetNode<RichTextLabel>("UI/RootUI/RightPanel/RightVBox/LogRichTextLabel");
		debugLabel = GetNode<Label>("UI/RootUI/DebugLabel");

		abilityButton1 = GetNode<Button>("UI/RootUI/LeftPanel/LeftVBox/AbilityButtonsVbox/AbilityButton1");
		abilityButton2 = GetNode<Button>("UI/RootUI/LeftPanel/LeftVBox/AbilityButtonsVbox/AbilityButton2");
		abilityButton3 = GetNode<Button>("UI/RootUI/LeftPanel/LeftVBox/AbilityButtonsVbox/AbilityButton3");

		sfxPlayerAttack = GetNode<AudioStreamPlayer>("SfxPlayerAttack");
		sfxEnemyAttack = GetNode<AudioStreamPlayer>("SfxEnemyAttack");
		sfxEnemyDeath = GetNode<AudioStreamPlayer>("SfxEnemyDeath");
		sfxFloorClear = GetNode<AudioStreamPlayer>("SfxFloorClear");
		sfxEnemyHit = GetNode<AudioStreamPlayer>("SfxEnemyHit");
		sfxPlayerHit = GetNode<AudioStreamPlayer>("SfxPlayerHit");

		player.GridPosition = PlayerSpawnCell;
		player.SnapToGrid();
		player.Health = runState.PlayerHealth;
		player.MaxHealth = runState.BaseMaxHealth;
		player.Damage = runState.BaseDamage;

		UpdateAbilityButtons();

		abilityButton1.Pressed += async () => await TryUseAbilityAsync(1);
		abilityButton2.Pressed += async () => await TryUseAbilityAsync(2);
		abilityButton3.Pressed += async () => await TryUseAbilityAsync(3);

		RunEffects.OnFloorStarted(player, runState);

		GD.Print($"Start scene ready: {SceneFilePath}");
		UpdateDebugOverlay();
	}

	public RunState GetRunState()
	{
		return GetNode<RunState>("/root/RunState");
	}

	public Player GetPlayer()
	{
		return GetNode<Player>("Player");
	}

	// PLAYER ACTIONS
	public bool CanPlayerAct()
	{
		return waitingForPlayerInput;
	}

	public async Task ExecutePlayerActionAsync(CombatAction action)
	{
		if (!waitingForPlayerInput || action == null)
			return;

		waitingForPlayerInput = false;

		await ExecuteActionAsync(action);

		await ToSignal(GetTree().CreateTimer(0.04f), "timeout");
		await ResolveEnemyActions();

		UpdateDebugOverlay();
		FinishRound();
	}

	// ENEMY ACTIONS
	public async Task ResolveEnemyActions()
	{
		var enemies = GetTree().GetNodesInGroup("Enemies");

		foreach (Enemy enemy in enemies)
		{
			if (enemy == null || !IsInstanceValid(enemy))
				continue;

			CombatAction action = enemy.BuildAction();
			await ExecuteActionAsync(action);
			await ToSignal(GetTree().CreateTimer(0.04f), "timeout");
		}
	}

	// MAP LOGIC
	public void FinishRound()
	{
		GD.Print($"Round {roundNumber} complete.");
		roundNumber++;
		waitingForPlayerInput = true;
		TickAbilityCooldowns();
		UpdateAbilityButtons();
		UpdateDebugOverlay();
	}

	// HELPER METHODS
	public async Task ExecuteActionAsync(CombatAction action)
	{
		switch (action.Type)
		{
			case CombatActionType.Move:
				ExecuteMove(action);
				break;

			case CombatActionType.Attack:
				await ExecuteAttackAsync(action);
				break;

			case CombatActionType.Skip:
				if (action.Actor is Player)
					AddLogMessage("You wait.");
				break;
		}
	}

	private void ExecuteMove(CombatAction action)
	{
		if (action.Actor is Player player)
		{
			player.GridPosition = action.TargetCell;
			player.SnapToGrid();
		}
		else if (action.Actor is Enemy enemy)
		{
			enemy.GridPosition = action.TargetCell;
			enemy.SnapToGrid();
			AddLogMessageRaw($"[color=red]{enemy.Name}[/color] moves.");
		}
	}

	private async Task ExecuteAttackAsync(CombatAction action)
	{
		if (action.Actor is Player player && action.TargetEnemy != null)
		{
			Enemy target = action.TargetEnemy;
			int finalDamage = RunEffects.GetEffectiveDamage(player, GetRunState());

			await player.PlayAttackLunge(action.Direction);
			sfxPlayerAttack.Play();
			await target.PlayDamageFlash();

			AddLogMessageRaw(
				$"You strike [color=red]{target.Name}[/color] for [color=yellow]{finalDamage}[/color] damage."
			);

			target.TakeDamage(finalDamage);
			sfxEnemyHit.Play();

			if (player.NextAttackBuffed)
			{
				player.NextAttackBuffed = false;
				UpdateDebugOverlay();
			}

			if (target.Health <= 0)
			{
				AddLogMessageRaw($"[color=red]{target.Name}[/color] is slain.");
				await target.PlayDeathAnimation();
				sfxEnemyDeath.Play();
				target.FinalizeDeath();
			}
		}
		else if (action.Actor is Enemy enemy && action.TargetPlayer != null)
		{
			await enemy.PlayAttackLunge(action.Direction);
			await action.TargetPlayer.PlayHitReaction();
			sfxPlayerHit.Play();
			action.TargetPlayer.TakeDamage(action.Damage);
			AddLogMessageRaw(
				$"[color=red]{enemy.Name}[/color] attacks. You lose [color=yellow]{action.Damage}[/color] HP."
			);
		}
	}

	private async Task TryUseAbilityAsync(int slot)
	{
		if (!CanPlayerAct())
			return;

		RunState runState = GetRunState();

		RunState.AbilityType ability = RunState.AbilityType.None;
		int cooldown = 0;

		switch (slot)
		{
			case 1:
				ability = runState.AbilitySlot1;
				cooldown = ability1Cooldown;
				break;
			case 2:
				ability = runState.AbilitySlot2;
				cooldown = ability2Cooldown;
				break;
			case 3:
				ability = runState.AbilitySlot3;
				cooldown = ability3Cooldown;
				break;
		}

		if (ability == RunState.AbilityType.None)
			return;

		if (cooldown > 0)
		{
			AddLogMessageRaw(
				$"[color=cyan]{GetAbilityDisplayName(ability)}[/color] is on cooldown for [color=yellow]{cooldown}[/color] more turn(s)."
			);
			return;
		}

		switch (ability)
		{
			case RunState.AbilityType.AttackBuff:
				UseAttackBuff();
				break;

			case RunState.AbilityType.Heal:
				await UseHealAsync();
				break;

			case RunState.AbilityType.Whirlwind:
				await UseWhirlwindAsync();
				break;
		}

		int newCooldown = ability switch
		{
			RunState.AbilityType.AttackBuff => 2,
			RunState.AbilityType.Heal => 4,
			RunState.AbilityType.Whirlwind => 3,
			_ => 0
		};

		switch (slot)
		{
			case 1:
				ability1Cooldown = newCooldown;
				break;
			case 2:
				ability2Cooldown = newCooldown;
				break;
			case 3:
				ability3Cooldown = newCooldown;
				break;
		}

		UpdateAbilityButtons();
		UpdateDebugOverlay();
	}
	private void TickAbilityCooldowns()
	{
		if (ability1Cooldown > 0)
			ability1Cooldown--;

		if (ability2Cooldown > 0)
			ability2Cooldown--;

		if (ability3Cooldown > 0)
			ability3Cooldown--;
	}
	private int GetAbilityCooldownTurns(RunState.AbilityType abilityType)
	{
		return abilityType switch
		{
			RunState.AbilityType.Whirlwind => 3,
			RunState.AbilityType.AttackBuff => 2,
			RunState.AbilityType.Heal => 4,
			_ => 0
		};
	}
	private void UseAttackBuff()
	{
		Player player = GetPlayer();

		player.NextAttackBuffed = true;
		AddLogMessageRaw($"You use [color=cyan]Attack Buff[/color].");
		UpdateDebugOverlay();
	}
	private async Task UseHealAsync()
	{
		Player player = GetPlayer();

		int healAmount = 5;
		int oldHealth = player.Health;
		player.Health = Math.Min(player.Health + healAmount, player.MaxHealth);

		int actualHeal = player.Health - oldHealth;

		AddLogMessageRaw(
			$"You use [color=cyan]Heal[/color] and restore [color=green]{actualHeal} HP[/color]."
		);

		UpdateDebugOverlay();

		await EndPlayerTurnAsync();
	}
	private async Task UseWhirlwindAsync()
	{
		Player player = GetPlayer();
		RunState runState = GetRunState();

		var enemies = GetTree().GetNodesInGroup("Enemies");
		bool hitAnyEnemy = false;

		foreach (Enemy enemy in enemies)
		{
			if (enemy == null || !IsInstanceValid(enemy) || enemy.Health <= 0)
				continue;

			Vector2I delta = enemy.GridPosition - player.GridPosition;
			bool isAdjacent =
				Math.Abs(delta.X) <= 1 &&
				Math.Abs(delta.Y) <= 1 &&
				delta != Vector2I.Zero;

			if (!isAdjacent)
				continue;

			hitAnyEnemy = true;

			int damage = RunEffects.GetEffectiveDamage(player, runState);

			await enemy.PlayDamageFlash();

			AddLogMessageRaw(
				$"Whirlwind hits [color=red]{enemy.Name}[/color] for [color=yellow]{damage}[/color] damage."
			);

			enemy.TakeDamage(damage);
			sfxEnemyHit.Play();

			if (enemy.Health <= 0)
			{
				AddLogMessageRaw($"[color=red]{enemy.Name}[/color] is slain.");
				await enemy.PlayDeathAnimation();
				sfxEnemyDeath.Play();
				enemy.FinalizeDeath();
			}
		}

		if (!hitAnyEnemy)
		{
			AddLogMessageRaw($"You use [color=cyan]Whirlwind[/color], but hit nothing.");
		}

		UpdateDebugOverlay();
		await EndPlayerTurnAsync();
	}
	private string GetAbilityDisplayName(RunState.AbilityType abilityType)
	{
		return abilityType switch
		{
			RunState.AbilityType.Whirlwind => "Whirlwind",
			RunState.AbilityType.AttackBuff => "Attack Buff",
			RunState.AbilityType.Heal => "Heal",
			_ => "Empty"
		};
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

	public void OnEnemyRemoved()
	{
		CallDeferred(nameof(HandleEnemyRemoved));
	}

	private void HandleEnemyRemoved()
	{
		AddLogMessage("Enemies remaining: " + GetTree().GetNodesInGroup("Enemies").Count, "system");
		CheckForLevelCompletion();
		UpdateDebugOverlay();
	}

	private void CheckForLevelCompletion()
	{
		var enemies = GetTree().GetNodesInGroup("Enemies");
		if (enemies.Count == 0 && !allEnemiesDefeated)
		{
			allEnemiesDefeated = true;
			UpdateDebugOverlay();
			AddLogMessageRaw($"[color=yellow]Floor cleared.[/color]");
			_ = HandleFloorClearAsync();
		}
	}

	private async Task HandleFloorClearAsync()
	{
		sfxFloorClear.Play();
		await ToSignal(GetTree().CreateTimer(1.0f), "timeout");
		if (GetRunState().FloorNumber >= 5)
		{
			GetTree().ChangeSceneToFile("res://Victory.tscn");
		}
		else
		{
			LoadRewardScene();
		}
	}
	private async Task EndPlayerTurnAsync()
	{
		waitingForPlayerInput = false;

		await ToSignal(GetTree().CreateTimer(0.04f), "timeout");
		await ResolveEnemyActions();

		UpdateDebugOverlay();
		FinishRound();
	}

	private void LoadRewardScene()
	{
		var runState = GetRunState();
		var player = GetPlayer();

		if (string.IsNullOrEmpty(NextLevelPath))
		{
			GD.PrintErr("NextLevelPath is empty. Cannot send player to reward scene.");
			return;
		}

		if (string.IsNullOrEmpty(RewardScenePath))
		{
			GD.PrintErr("RewardScenePath is empty. Cannot load reward scene.");
			return;
		}

		runState.FloorNumber++;
		runState.PlayerHealth = player.Health;
		// runState.PlayerMaxHealth = player.MaxHealth;
		// runState.PlayerDamage = player.Damage;
		runState.PendingNextLevelPath = NextLevelPath;

		var error = GetTree().ChangeSceneToFile(RewardScenePath);
		if (error != Error.Ok)
		{
			GD.PrintErr($"Failed to load reward scene at path: {RewardScenePath}. Error: {error}");
		}
	}

	public void AddLogMessage(string message, string type = "default")
	{
		string colorTag = type switch
		{
			"player" => "white",
			"enemy" => "red",
			"heal" => "green",
			"system" => "yellow",
			_ => "lightgray"
		};

		logRichTextLabel.AppendText($"[color={colorTag}]{message}[/color]\n");
	}

	public void AddLogMessageRaw(string bbcodeMessage)
	{
		logRichTextLabel.AppendText(bbcodeMessage + "\n");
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
		
		floorLabel.Clear();
		floorLabel.AppendText($"Floor: {runState.FloorNumber}");

		healthLabel.Clear();
		healthLabel.AppendText($"Health: [color=green]{player.Health}[/color] / [color=blue]{player.MaxHealth}[/color]");

		damageLabel.Clear();
		damageLabel.AppendText($"Damage: [color=red]{player.Damage}[/color]");

		enemiesDefeatedLabel.Clear();
		enemiesDefeatedLabel.AppendText($"Enemies Defeated: {runState.EnemiesDefeated}");

		totalDamageLabel.Clear();
		totalDamageLabel.AppendText($"Total Damage Dealt: {runState.TotalDamageDealt}");

		boonLabel.Clear();
		boonLabel.AppendText(
			$"Current Boons: [color=yellow]{(runState.OwnedBoons.Count > 0 ? string.Join(", ", runState.OwnedBoons) : "None")}[/color]\n" +
			$"Current Weapon: [color=lightgray]{runState.CurrentWeapon}[/color]\n" +
			$"Current Gear: [color=orange]{runState.CurrentGear}[/color]"
		);
	}
	private void UpdateAbilityButtons()
	{
		RunState runState = GetRunState();

		abilityButton1.Text = ability1Cooldown > 0
			? $"1: {GetAbilityDisplayName(runState.AbilitySlot1)} ({ability1Cooldown})"
			: $"1: {GetAbilityDisplayName(runState.AbilitySlot1)}";

		abilityButton2.Text = ability2Cooldown > 0
			? $"2: {GetAbilityDisplayName(runState.AbilitySlot2)} ({ability2Cooldown})"
			: $"2: {GetAbilityDisplayName(runState.AbilitySlot2)}";

		abilityButton3.Text = ability3Cooldown > 0
			? $"3: {GetAbilityDisplayName(runState.AbilitySlot3)} ({ability3Cooldown})"
			: $"3: {GetAbilityDisplayName(runState.AbilitySlot3)}";
	}
}
