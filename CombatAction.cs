using Godot;

public enum CombatActionType
{
    None,
    Move,
    Attack,
    Skip
}

public class CombatAction
{
    public CombatActionType Type { get; set; } = CombatActionType.None;

    public Node2D Actor { get; set; }
    public Vector2I Direction { get; set; }
    public Vector2I TargetCell { get; set; }

    public Enemy TargetEnemy { get; set; }
    public Player TargetPlayer { get; set; }

    public int Damage { get; set; }
}