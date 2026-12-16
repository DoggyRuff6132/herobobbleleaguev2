using Godot;
using System;
using HeroBobbleLeague.UnitStats;

public partial class BoardUnit : Node3D
{
    [Export] public UnitStats baseStats {get; private set;}
    private int _currentHealth;
    private int _maxHealth;

    private float m_moveForce = 0f;
    private Vector3 m_moveDirection = Vector3.Zero;
    private Vector3? m_abilityTargetLocation = null;
    [Export] Node3D tapIndicator;
    public bool m_isAbilityTapped = false;

    public Action<float, Vector3> MovementSet;
    public Action<Vector3?> AbilityTargetLocationSet;

    public void SetMovement(float forceProportion, Vector3 direction)
    {
        m_moveForce = baseStats.MaxForce * forceProportion;
        m_moveDirection = direction;
        MovementSet(forceProportion, direction);
    }
    public void SetAbilityTargetLocation(Vector3? targetLocation)
    {
        m_abilityTargetLocation = targetLocation;
        SetAbilityTap(false);
        AbilityTargetLocationSet(targetLocation);
    }
    public void SetAbilityTap(bool val)
    {
        m_isAbilityTapped = val;
        tapIndicator.Visible = val;
        if (m_isAbilityTapped)
        {
            m_abilityTargetLocation = null;
        }
    }
    public void FlipAbilityTap()
    {
        SetAbilityTap(!m_isAbilityTapped);
    }
    public BoardUnit UpgradeUnit(Upgrade upgrade)
    {
        throw new NotImplementedException();
    }
    // public void AddStatusEffect(StatusEffect effect)
    // {
        
    // }
    public void Move()
    {
        throw new NotImplementedException();
    }
}

public enum Upgrade
{
    RED = 0,
    GREEN = 1,
    BLUE = 2
}