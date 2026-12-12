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
    private bool m_isAbilityTapped = false;

    public void SetMovement(float forceProportion, Vector3 direction)
    {
        m_moveForce = baseStats.MaxForce * forceProportion;
        m_moveDirection = direction;
    }
    public void SetAbilityTargetLocation(Vector3 targetLocation)
    {
        m_abilityTargetLocation = targetLocation;
    }
    public void SetAbilityTap(bool val)
    {
        m_isAbilityTapped = val;
        if (m_isAbilityTapped)
        {
            m_abilityTargetLocation = null;
        }
    }
    public void FlipAbilityTap()
    {
        m_isAbilityTapped = !m_isAbilityTapped;
        if (m_isAbilityTapped)
        {
            m_abilityTargetLocation = null;
        }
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