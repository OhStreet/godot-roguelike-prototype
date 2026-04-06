using Godot;
using System;

public partial class RunState : Node
{
	public int FloorNumber = 1;
	public int PlayerHealth = 20;
	public int PlayerMaxHealth = 20;
	public int PlayerDamage = 1;
	public int EnemiesDefeated = 0;
	public int TotalDamageDealt = 0;

	public void ResetRun()
	{
		FloorNumber = 1;
		PlayerHealth = PlayerMaxHealth;
		EnemiesDefeated = 0;
		TotalDamageDealt = 0;
		PlayerDamage = 1;
	}
	
}
