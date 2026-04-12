using System;

public static class RunEffects
{
	public static int GetEffectiveMaxHealth(Player player, RunState runState)
	{
		int maxHealth = runState.BaseMaxHealth;

		if (runState.CurrentGear == RunState.GearType.IronCharm)
			maxHealth += 15;

		return maxHealth;
	}

	public static int GetEffectiveDamage(Player player, RunState runState)
	{
		int damage = runState.BaseDamage;

		if (runState.CurrentGear == RunState.GearType.RageMask && player.Health * 2 < GetEffectiveMaxHealth(player, runState))
		{
			damage += 2;
		}

		if (player.NextAttackBuffed)
		{
			damage *= 2;
		}

		return damage;
	}

	public static void SyncPlayerStats(Player player, RunState runState)
	{
		player.MaxHealth = GetEffectiveMaxHealth(player, runState);
		player.Damage = GetEffectiveDamage(player, runState);
		player.Health = Math.Min(player.Health, player.MaxHealth);
	}

	public static void OnFloorStarted(Player player, RunState runState)
	{
		SyncPlayerStats(player, runState);

		if (runState.OwnedBoons.Contains(RunState.BoonType.LesserRegen))
		{
			player.Health = Math.Min(player.Health + 1, player.MaxHealth);
		}

		SyncPlayerStats(player, runState);
	}

	public static void OnEnemyKilled(Player player, RunState runState, Start map)
	{
		if (runState.OwnedBoons.Contains(RunState.BoonType.HealOnKill))
		{
			player.Health = Math.Min(player.Health + 1, GetEffectiveMaxHealth(player, runState));
			map.AddLogMessageRaw($"[color=green]Life Tap[/color] restores [color=green]1 HP[/color].");
		}

		if (runState.OwnedBoons.Contains(RunState.BoonType.CrushingWeight))
		{
			int newTier = runState.EnemiesDefeated / 5;

			if (newTier > runState.CrushingWeightTiersAwarded)
			{
				int tiersGained = newTier - runState.CrushingWeightTiersAwarded;
				runState.BaseDamage += tiersGained;
				runState.CrushingWeightTiersAwarded = newTier;

				map.AddLogMessageRaw($"[color=orange]Crushing Weight[/color] grants [color=yellow]+{tiersGained} damage[/color].");
			}
		}

		SyncPlayerStats(player, runState);
	}
}