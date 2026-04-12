using System;
using Godot;
using System.Linq;

public static class RewardPools
{
    public static RewardOption[] BuildRewardOptions(RunState runState)
    {
        var statPool = BuildStatRewardPool();
        var boonPool = BuildBoonRewardPool();
        var itemPool = BuildItemRewardPool();

        // Filter pools based on current run state to avoid offering redundant or conflicting rewards
        var filteredBoonPool = FilterBoons(boonPool, runState);
        var filteredItemPool = FilterItems(itemPool, runState);

        return
        [
            PickRandom(statPool),
            PickRandom(filteredBoonPool.Length > 0 ? filteredBoonPool : boonPool),
            PickRandom(filteredItemPool.Length > 0 ? filteredItemPool : itemPool)
        ];
    }

    // POOL BUILDERS
    // STAT POOL
    public static RewardOption[] BuildStatRewardPool()
    {
        return
        [
            new RewardOption
            {
                Category = RewardCategory.Stat,
                Name = "Damage Boost",
                Description = "Increase your damage by 1.",
                ApplyEffect = (runState) => runState.BaseDamage += 1
            },
            new RewardOption
            {
                Category = RewardCategory.Stat,
                Name = "Health Boost",
                Description = "Increase your max health by 5.",
                ApplyEffect = (runState) =>
                {
                    runState.BaseMaxHealth += 5;
                    runState.PlayerHealth += 5;
                }
            },
            new RewardOption
            {
                Category = RewardCategory.Stat,
                Name = "Full Heal",
                Description = "Fully restore your health.",
                ApplyEffect = (runState) => runState.PlayerHealth = runState.BaseMaxHealth

            }
        ];
    }
    // BOON POOL
    public static RewardOption[] BuildBoonRewardPool()
    {
        return
        [
            new RewardOption
            {
                Category = RewardCategory.Boon,
                Name = "Life Tap",
                Description = "Heal 1 whenever you kill an enemy.",
                BoonType = RunState.BoonType.HealOnKill,
                ApplyEffect = (runState) => runState.OwnedBoons.Add(RunState.BoonType.HealOnKill)
            },
            new RewardOption
            {
                Category = RewardCategory.Boon,
                Name = "Lesser Regeneration",
                Description = "Heal 1 HP at the start of each floor.",
                BoonType = RunState.BoonType.LesserRegen,
                ApplyEffect = (runState) => runState.OwnedBoons.Add(RunState.BoonType.LesserRegen)
            },
            new RewardOption
            {
                Category = RewardCategory.Boon,
                Name = "Crushing Weight",
                Description = "For every 5 enemies you defeat, gain +1 damage permanently.",
                BoonType = RunState.BoonType.CrushingWeight,
                ApplyEffect = (runState) => runState.OwnedBoons.Add(RunState.BoonType.CrushingWeight)
            }
        ];
    }
    private static RewardOption[] FilterBoons(RewardOption[] pool, RunState runState)
    {
        return pool
            .Where(option => option.BoonType == RunState.BoonType.None
                        || !runState.OwnedBoons.Contains(option.BoonType))
            .ToArray();
    }
    // ITEM POOL
    public static RewardOption[] BuildItemRewardPool()
    {
        return
        [
            new RewardOption
            {
                Category = RewardCategory.Item,
                Name = "Iron Charm",
                Description = "Increase max health by 15 while worn.",
                GearType = RunState.GearType.IronCharm,
                ApplyEffect = (runState) => runState.CurrentGear = RunState.GearType.IronCharm
            },
            new RewardOption
            {
                Category = RewardCategory.Item,
                Name = "Rage Mask",
                Description = "When health drops below 50%, gain +2 damage.",
                GearType = RunState.GearType.RageMask,
                ApplyEffect = (runState) => runState.CurrentGear = RunState.GearType.RageMask
            }
        ];
    }
    private static RewardOption[] FilterItems(RewardOption[] pool, RunState runState)
    {
        return pool
            .Where(option => option.GearType == RunState.GearType.None
                        || option.GearType != runState.CurrentGear)
            .ToArray();
    }

    // HELPERS
    private static RewardOption PickRandom(RewardOption[] pool)
    {
        if (pool == null || pool.Length == 0)
            throw new InvalidOperationException("Reward pool is empty.");
        int index = GD.RandRange(0, pool.Length - 1);
        return pool[index];
    }

}