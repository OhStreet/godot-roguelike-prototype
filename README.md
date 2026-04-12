# Godot Grid Roguelike Prototype

Turn-based grid roguelike built in Godot 4.4.1 with C#.

## Current features
- Grid-based player movement and combat
- Turn-based enemy resolution
- Multiple combat floors plus a boss floor
- Reward selection between non-boss floors
- Active abilities with cooldowns
- Persistent run state across scenes
- Sound effects and combat feedback
- Start menu, game over, and victory screens

## Main scripts
- `Start.cs` - combat floor controller, turn flow, abilities, UI, and scene transitions
- `Player.cs` - input handling, action building, player combat state, and reactions
- `Enemy.cs` - enemy action building, damage/death handling, and enemy reactions
- `CombatAction.cs` - shared action data for move, attack, and skip
- `RunState.cs` - persistent run data, stats, rewards, and ability slots
- `RunEffects.cs` - derived stat calculations and passive effect resolution
- `RewardScene.cs` - reward selection and next-floor transition
- `RewardPools.cs` - reward generation and filtering
- `EndScreenRoot.cs` - shared logic for victory and game over screens
- `StartMenuRoot.cs` - start menu button flow