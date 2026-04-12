using System;

public class RewardOption
{
    public RewardCategory Category;
    public string Name;
    public string Description;
    public Action<RunState> ApplyEffect;

    public RunState.BoonType BoonType = RunState.BoonType.None;
    public RunState.GearType GearType = RunState.GearType.None;
    public RunState.WeaponType WeaponType = RunState.WeaponType.None;
}

public enum RewardCategory
{
    Stat,
    Boon,
    Item
}