using Godot;
using System.Collections.Generic;

public partial class RunState : Node
{
	// Player base stats
	public int PlayerHealth = 50;      // saved current health between scenes
	public int BaseMaxHealth = 50;   // base max health for now
	public int BaseDamage = 2;        // base damage for now

	public AbilityType AbilitySlot1 = AbilityType.Whirlwind;
	public AbilityType AbilitySlot2 = AbilityType.AttackBuff;
	public AbilityType AbilitySlot3 = AbilityType.Heal;

	// This is how we would do it once we have a system that affects what abilities the player has access to, like classes or weapons that grant abilities, etc.
	// public AbilityType AbilitySlot1 = AbilityType.None;
	// public AbilityType AbilitySlot2 = AbilityType.None;
	// public AbilityType AbilitySlot3 = AbilityType.None;

	// Build state
	public HashSet<BoonType> OwnedBoons = new();
	public WeaponType CurrentWeapon = WeaponType.None;
	public GearType CurrentGear = GearType.None;

	// Run stats
	public int FloorNumber = 1;
	public int EnemiesDefeated = 0;
	public int TotalDamageDealt = 0;
	public int CrushingWeightTiersAwarded = 0;
	public string PendingNextLevelPath = "";

	public enum BoonType
	{
		None,
		HealOnKill,
		LesserRegen,
		CrushingWeight
	}

	public enum WeaponType
	{
		None
	}

	public enum GearType
	{
		None,
		IronCharm,
		RageMask
	}

	public enum AbilityType
	{
		None,
		Whirlwind,
		AttackBuff,
		Heal,
	}

	public void ResetRun()
	{
		FloorNumber = 1;
		BaseMaxHealth = 50;
		PlayerHealth = 50;
		BaseDamage = 1;

		EnemiesDefeated = 0;
		TotalDamageDealt = 0;
		CrushingWeightTiersAwarded = 0;
		PendingNextLevelPath = "";

		OwnedBoons.Clear();
		CurrentWeapon = WeaponType.None;
		CurrentGear = GearType.None;
		AbilitySlot1 = AbilityType.Whirlwind;
		AbilitySlot2 = AbilityType.AttackBuff;
		AbilitySlot3 = AbilityType.Heal;
	}
}
